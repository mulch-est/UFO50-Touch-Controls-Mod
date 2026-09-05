mode_debug = DEBUG_MODE;

t_last_x_raw = 0;
t_last_y_raw = 0;
t_last_x = 0;
t_last_y = 0;

getTouchInput = function(){
    t_hold_up = false;
    t_hold_down = false;
    t_hold_left = false;
    t_hold_right = false;
    t_hold_a = false;
    t_hold_b = false;
    t_press_up = false;
    t_press_down = false;
    t_press_left = false;
    t_press_right = false;
    t_press_a = false;
    t_press_b = false;
    t_press_start = false;
    t_release_a = false;
    t_release_b = false;

    var cam = view_get_camera(0);
    var cx = camera_get_view_x(cam);
    var cy = camera_get_view_y(cam);

    // Check up to 5 fingers / touch inputs
    for (var i = 0; i < 5; i++) {
        var is_hold = device_mouse_check_button(i, mb_left);
        var is_press = device_mouse_check_button_pressed(i, mb_left);
        var is_release = device_mouse_check_button_released(i, mb_left);

        if (!is_hold && !is_press && !is_release) continue;

        var tx = MX_CORRECTED;
        var ty = MY_CORRECTED;

        var dpad_dist = point_distance(tx, ty, DPAD_CX, DPAD_CY);
        if (dpad_dist <= DPAD_COL_R && dpad_dist > DPAD_DEADZONE_R) {
            if (ty < DPAD_CY - DPAD_DEADZONE_R){
                if (is_hold) t_hold_up = true;
                if (is_press) t_press_up = true;
            }
            if (ty > DPAD_CY + DPAD_DEADZONE_R){
                if (is_hold) t_hold_down = true;
                if (is_press) t_press_down = true;
            }
            if (tx < DPAD_CX - DPAD_DEADZONE_R){
                if (is_hold) t_hold_left = true;
                if (is_press) t_press_left = true;
            }
            if (tx > DPAD_CX + DPAD_DEADZONE_R){
                if (is_hold) t_hold_right = true;
                if (is_press) t_press_right = true;
            }
        } else if (point_distance(tx, ty, A_CX, A_CY) <= BTN_COL_R) {
            if (is_hold) t_hold_a = true;
            if (is_press) t_press_a = true;
            if (is_release) t_release_a = true;
        } else if (point_distance(tx, ty, B_CX, B_CY) <= BTN_COL_R) {
            if (is_hold) t_hold_b = true;
            if (is_press) t_press_b = true;
            if (is_release) t_release_b = true;
        } else if (point_in_rectangle(tx, ty, START_PTS!)) {
            if (is_press) t_press_start = true;
        }
    }
}

