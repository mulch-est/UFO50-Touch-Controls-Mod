#load "utils.csx"

// Load code blocks
GPP gpp = new GPP();
gpp.Load(Path.Combine(scriptDir, "config.gpp"));
var gml = LoadGmlBlocks(Path.Combine(scriptDir, "blocks.gml"), gpp);

// Import touch_ui sprites
RunUMTScriptWithPath(
    "ImportGraphics.csx", 
    Path.Combine(scriptDir, "Sprites")
);

UndertaleSprite touchSprite = Data.Sprites.ByName("spr_touch_ui");
if (touchSprite == null) ScriptError("Sprite Import Error!");

// Create touch_ui object
UndertaleGameObject touchObj = new UndertaleGameObject();
touchObj.Name = Data.Strings.MakeString("obj_touch_ui");
touchObj.Sprite = touchSprite;
touchObj.Persistent = true;
Data.GameObjects.Add(touchObj);

GiveObjEventAction(
    touchObj,
    (int)EventType.Create, 0,
    "gml_Object_obj_touch_ui_Create_0"
);

GiveObjEventAction(
    touchObj,
    (int)EventType.Draw, 0,
    "gml_Object_obj_touch_ui_Draw_0"
);

// Import Create and Draw scripts
ImportGmlProcessed(Path.Combine(scriptDir, "Scripts"), gpp);

// Edit the rmInit to initialize our UI at startup
AppendToGmlScript(
    "gml_Room_rmInit_Create", 
    gml["TouchUI.Spawn"]
);

// Edit the code that re-activates core objects on pause
EditGmlScript(
    "gml_GlobalScript_scrActivateCoreObjects",
    (gml["TouchUI.Activate"], GmlInsertion.EndOfFunction)
);

// Edit input code to call and absorb GetTouchInput
EditGmlScript(
    "gml_GlobalScript_scrGetInput",
    (
        gml["Input.PrepareTouch"],
        GmlInsertion.StartOfFunction
    ),
    ( // optional
        gml["Input.HandleStart"],
        GmlInsertion.BeforeText("if (pressStart)")
    ),
    (
        gml["Input.HandleAll"],
        GmlInsertion.BeforeText("if (holdLeft && holdRight)")
    )
);

// Pause handler when in-game
EditGmlScript(
    "gml_GlobalScript_scrGetInputBothStart",
    (
        gml["Input.HandleStart"],
        GmlInsertion.BeforeText("bPressStart[p] = pressStart;")
    )
);

importGroup.Import();


