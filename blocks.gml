[TouchUI.Spawn]
if (!instance_exists(obj_touch_ui)) {
    instance_create_depth(0, 0, -9999, obj_touch_ui);
}

[TouchUI.Activate]
instance_activate_object(obj_touch_ui);

[Input.PrepareTouch]
obj_touch_ui.getTouchInput();

[Input.HandleStart]
pressStart = pressStart || obj_touch_ui.t_press_start;

[Input.HandleAll]
// Populate the input script's relevant vars with our touch info
holdUp = holdUp || obj_touch_ui.t_hold_up;
holdDown = holdDown || obj_touch_ui.t_hold_down;
holdLeft = holdLeft || obj_touch_ui.t_hold_left;
holdRight = holdRight || obj_touch_ui.t_hold_right;

pressUp = pressUp || obj_touch_ui.t_press_up;
pressDown = pressDown || obj_touch_ui.t_press_down;
pressLeft = pressLeft || obj_touch_ui.t_press_left;
pressRight = pressRight || obj_touch_ui.t_press_right;

fire1 = fire1 || obj_touch_ui.t_hold_b;
fire2 = fire2 || obj_touch_ui.t_hold_a;
fire1pressed = fire1pressed || obj_touch_ui.t_press_b;
fire2pressed = fire2pressed || obj_touch_ui.t_press_a;
fire1released = fire1released || obj_touch_ui.t_release_b;
fire2released = fire2released || obj_touch_ui.t_release_a;

pressStart = pressStart || obj_touch_ui.t_press_start;

[Menu.DebugItem]
// gml_Object_oPauseMenu_Other_10, 11
// Insert over scrMenuSpacer(MENU_BIG_SPACER);
// both profile and non-profile case
OP_TOUCHDEBUG = scrMenuItem(TYPE_SINGLE, "DEBUG TOUCH");

[Menu.DebugCall]
// Insert in the case checking code
// before case OP_QUIT
case OP_TOUCHDEBUG:
    scrSfxLibrary(soundToggle[currentSoundSet]);
    toggleTouchDebug(); // not defined
    break;

