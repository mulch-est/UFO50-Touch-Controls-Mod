using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using Underanalyzer.Decompiler;

string cliDir = AppDomain.CurrentDomain.BaseDirectory;
string scriptDir = Path.GetDirectoryName(ScriptPath);

GlobalDecompileContext globalContext = new(Data);
IDecompileSettings settings = Data.ToolInfo.DecompilerSettings;

UndertaleModLib.Compiler.CodeImportGroup importGroup = new(Data) {
    MainThreadAction = MainThreadAction
};

void EditGmlScript(string scriptName, params (string contentToInsert, Func<string, string, string> gmlInsertion)[] edits)
{
    if (edits == null || edits.Length == 0) return;

    UndertaleCode codeObj = Data.Code.ByName(scriptName);
    if (codeObj == null) return;
    
    var context = new DecompileContext(globalContext, codeObj, settings);
    string currentGml = context.DecompileToString();

    foreach (var (newContent, contentResolver) in edits)
    {
        currentGml = contentResolver(currentGml, newContent);
    }

    //Console.WriteLine($"EditGmlScript({scriptName}):");
    //Console.WriteLine($"{currentGml}");

    importGroup.QueueReplace(codeObj, currentGml);
}

void AppendToGmlScript(string scriptName, string newContent)
{
    UndertaleCode codeObj = Data.Code.ByName(scriptName);
    if (codeObj == null) return;
    importGroup.QueueAppend(codeObj, newContent);
}

void RunUMTScriptWithPath(string scriptName, string argPath)
{
    Environment.SetEnvironmentVariable("UTMT_IMPORT_DIR", argPath);

    string runDir = Path.Combine(scriptDir, "UMT", scriptName);
    RunUMTScript(runDir);
}

void GiveObjEventAction(UndertaleGameObject obj, int eventType, uint subtype, string codeName)
{
    UndertaleCode codeObj = Data.Code.ByName(codeName);
    if (codeObj == null) return;

    var ev = new UndertaleGameObject.Event();
    ev.EventSubtype = subtype;

    var evAction = new UndertaleGameObject.EventAction();
    evAction.CodeId = codeObj;

    ev.Actions.Add(evAction);
    obj.Events[eventType].Add(ev);
}

public static class GmlInsertion
{
    private static string InsertOnLine(string gmlText, string newContent, Func<List<string>, int> lineResolver)
    {
        List<string> lineList = new List<string>(
            gmlText.Replace("\r\n", "\n").Split('\n')
        );

        int lineNo = lineResolver(lineList);
        int insertIndex = Math.Clamp(lineNo - 1, 0, lineList.Count);

        /*Console.WriteLine($"InsertOnLine({insertIndex + 1}):");
        for(var i = 0; i < lineList.Count; i++)
        {
            Console.WriteLine($"{i + 1}: {lineList[i]}");
        }*/

        lineList.Insert(insertIndex, newContent);
        return string.Join(Environment.NewLine, lineList);
    }

    public static Func<string, string, string> Line(int lineNo)
    {
        return (string gmlText, string newContent) => {
            return InsertOnLine(gmlText, newContent, _ => lineNo);
        };
    }

    public static string StartOfFunction(string gml, string content)
    {
        return InsertOnLine(gml, content, StartOfFunctionLineResolver);
    }

    public static string EndOfFunction(string gml, string content)
    {
        return InsertOnLine(gml, content, EndOfFunctionLineResolver);
    }

    public static Func<string, string, string> BeforeText(string text)
    {
        return (string gmlText, string newContent) => {
            return InsertOnLine(
                gmlText, newContent, 
                BeforeTextLineResolver(text)
            );
        };
    }

    private static Func<List<string>, int> BeforeTextLineResolver(string text)
    {
        return lineList =>
        {
            for (int i=0; i<lineList.Count; i++)
            {
                if (lineList[i].Contains(text))
                {
                    return i + 1; // the exact line of the text
                }
            }
            return lineList.Count + 1;
        };
    }

    private static Func<List<string>, int> StartOfFunctionLineResolver = lineList =>
    {
        for (int i = 0; i < lineList.Count; i++)
        {
            if (lineList[i].Contains("{"))
            {
                return i + 2; // the line after the brace
            }
        }
        return 0; // not a function, insert at top
    };

    private static Func<List<string>, int> EndOfFunctionLineResolver = lineList =>
    {
        for (int i = lineList.Count - 1; i >= 0; i--)
        {
            if (lineList[i].Contains("}"))
            {
                return i + 1; // the exact line of the brace
            }
        }
        return lineList.Count + 1; // fall back to EOF
    };
}

public class GPP
{
    private Dictionary<string, string> _definitions = new Dictionary<string, string>();

    public void Load(string filePath)
    {
        string[] lines = File.ReadAllLines(filePath);
        foreach (string line in lines)
        {
            if (line.Trim().StartsWith("//")) continue;

            string[] statements = line.Trim().Split(
                ';',
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries
            );
            foreach (string statement in statements)
            {
                string[] decl = statement.Trim().Split(
                    '=', 2,
                    StringSplitOptions.RemoveEmptyEntries |
                    StringSplitOptions.TrimEntries
                );
                if (decl.Length != 2) continue;

                string key = decl[0];
                string val = decl[1];
                _definitions[key] = Process(val);
            }
        }
        // After loading, we add cx/cy to our positional definitions
        // done here to avoid adding twice in some expansions above
        foreach (var kvp in _definitions)
        {
            if (kvp.Key.EndsWith("X")) {
                _definitions[kvp.Key] = "(cx + " + kvp.Value + ")";
            } else if (kvp.Key.EndsWith("Y")) {
                _definitions[kvp.Key] = "(cy + " + kvp.Value + ")";
            }
        }
        /*foreach (KeyValuePair<string, string> kvp in _definitions)
        {
            Console.WriteLine($"{kvp.Key}:{kvp.Value}");
        }*/
    }

    public string Process(string gmlText)
    {
        string rt = gmlText;
        // substitute in descending length to avoid substring err
        foreach (var kvp in _definitions.OrderByDescending(k => k.Key.Length))
        {
            rt = rt.Replace(kvp.Key, kvp.Value);
        }
        return rt;
    }
}

Dictionary<string, string> LoadGmlBlocks(string filePath, GPP gpp)
{
    var blocks = new Dictionary<string, string>();
    if (!File.Exists(filePath))
    {
        ScriptError($"GML block file not found: {filePath}");
        return blocks;
    }

    string[] lines = File.ReadAllLines(filePath);
    string currentTag = null;
    StringBuilder currentContent = new StringBuilder();

    void SetTag()
    {
        if (currentTag != null)
        {
            string content = currentContent.ToString().Trim();
            blocks[currentTag] = gpp.Process(content);
        }
    }

    foreach (string line in lines)
    {
        // Check for tag headers like [BlockName]
        if (line.Trim().StartsWith("[") && line.Trim().EndsWith("]"))
        {
            SetTag();
            currentTag = line.Trim().Substring(1, line.Trim().Length - 2);
            currentContent.Clear();
        }
        else if (currentTag != null)
        {
            currentContent.AppendLine(line);
        }
    }

    SetTag();

    return blocks;
}

void ImportGmlProcessed(string gmlDir, GPP gpp)
{
    string tempDir = Path.Combine(scriptDir, "Temp");
    Directory.CreateDirectory(tempDir);

    // Process all files in passed dir
    string[] gmlPaths = Directory.GetFiles(gmlDir, "*.gml");
    foreach (string path in gmlPaths)
    {
        string content = File.ReadAllText(path);
        string gml = gpp.Process(content);

        string fileName = Path.GetFileName(path);
        string dest = Path.Combine(tempDir, fileName);
        File.WriteAllText(dest, gml);
    }

    // Use UMT's import script to inject them
    RunUMTScriptWithPath(
        "ImportGML.csx", 
        tempDir
    );
}

