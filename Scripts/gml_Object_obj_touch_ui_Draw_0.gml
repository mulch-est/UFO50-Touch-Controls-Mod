var cam = view_get_camera(0);
var cx = camera_get_view_x(cam);
var cy = camera_get_view_y(cam);

draw_sprite(spr_touch_ui, 0, DPAD_X, DPAD_Y);
draw_sprite(spr_touch_ui, 1, A_X, A_Y);
draw_sprite(spr_touch_ui, 2, B_X, B_Y);
draw_sprite(spr_touch_ui, 3, START_X, START_Y);

if (mode_debug) {
    draw_set_color(c_blue);
    draw_circle(DPAD_CX, DPAD_CY, DPAD_COL_R, true);
    draw_set_color(c_red);
    draw_circle(DPAD_CX, DPAD_CY, DPAD_DEADZONE_R, true);
    draw_set_color(c_orange);
    if (t_hold_left) draw_circle(DPAD_CX - DPAD_COL_R/2, DPAD_CY, DPAD_COL_R/2 - 8, false);
    if (t_hold_right) draw_circle(DPAD_CX + DPAD_COL_R/2, DPAD_CY, DPAD_COL_R/2 - 8, false);
    if (t_hold_up) draw_circle(DPAD_CX, DPAD_CY - DPAD_COL_R/2, DPAD_COL_R/2 - 8, false);
    if (t_hold_down) draw_circle(DPAD_CX, DPAD_CY + DPAD_COL_R/2, DPAD_COL_R/2 - 8, false);

    draw_set_color(c_blue);
    draw_circle(A_CX, A_CY, BTN_COL_R, !t_hold_a);
    draw_circle(B_CX, B_CY, BTN_COL_R, !t_hold_b);

    draw_rectangle(START_PTS!, true);

    // Active Touch Input Positions
    for (var i = 0; i < 5; i++) {
        if (device_mouse_check_button(i, mb_left)) {
            var mx = MX_RAW;
            var my = MY_RAW;
            var tx = MX_CORRECTED;
            var ty = MY_CORRECTED;

            draw_set_color(c_yellow);
            draw_circle(mx, my, 4, false);
            draw_set_color(c_green);
            draw_circle(tx, ty, 4, false);

            t_last_x_raw = mx;
            t_last_y_raw = my;
            t_last_x = tx;
            t_last_y = ty;
        }
    }

    draw_set_color(c_white);
    draw_set_font(-1);
    draw_text(cx + 10, cy + 10, "X: " + string(t_last_x_raw))
    draw_text(cx + 10, cy + 25, "Y: " + string(t_last_y_raw))
    draw_text(cx + 10, cy + 40, "cX: " + string(t_last_x))
    draw_text(cx + 10, cy + 55, "cY: " + string(t_last_y))
    draw_text(cx + 10, cy + 70, "camX: " + string(cx))
    draw_text(cx + 10, cy + 85, "camY: " + string(cy))
    draw_text(cx + 10, cy + 100, "fps: " + string(fps))
    draw_text(cx + 10, cy + 115, "Window: " + string(window_get_width()) + "x" + string(window_get_height()))
    draw_text(cx + 10, cy + 130, "Surface: " + string(SURF_SCALED_W) + "x" + string(SURF_SCALED_H))
    draw_text(cx + 10, cy + 145, "GUI: " + string(GUI_W) + "x" + string(GUI_H))
}

