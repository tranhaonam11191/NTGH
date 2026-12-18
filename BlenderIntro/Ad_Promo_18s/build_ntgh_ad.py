import math
import os
import random
import bpy

# ==============================================================================
# NTGH (Người Trong Giang Hồ) — 18s Gang Card-RPG Promo Ad V2 (Blender 5.2.3 LTS)
# Hồng Hưng Xã (Trần Hạo Nam jean+katana, Thái Tử, Đại Phi, Đầu Bự Tay Đấm Vàng)
# vs Đông Anh Xã (Hạ Sơn Hổ Quạ Đen, Tiếu Diện Hổ, Bôn Lôi Hổ Diệu Dương)
# + Mỹ nữ SSR (Hạt Tiêu, Hân Hân) | Bám sát cốt truyện, hàng trăm thẻ tướng đa dạng
# Format: 720x1280 (9:16 Vertical Portrait) | 30 FPS | 540 Frames (18.0s)
# ==============================================================================

ROOT = r"D:\Projects_UNITY\NTGH2\ntgh"
AD_DIR = os.path.join(ROOT, "BlenderIntro", "Ad_Promo_18s")
ASSETS_DIR = os.path.join(AD_DIR, "assets")
SFX_DIR = os.path.join(ROOT, r"Assets\FX Quest\Particles\Sounds")
INTRO_WAV = os.path.join(ROOT, r"Assets\Project\Audio\NTGH_BGM_HuongCang_Loop.wav")

BLEND_OUT = os.path.join(AD_DIR, "NTGH_Ad_Promo_18s.blend")
VIDEO_OUT = os.path.join(AD_DIR, "NTGH_Ad_Promo_18s.mp4")

FPS = 30
TOTAL_FRAMES = 540
RES_X = 720
RES_Y = 1280

CAM_Y = -10.0
CAM_LENS = 50.0
SENSOR_H = 36.0


def visible_size_at_y(plane_y):
    dist = abs(plane_y - CAM_Y)
    vis_h = dist * (SENSOR_H / CAM_LENS)
    vis_w = vis_h * (RES_X / RES_Y)
    return vis_w, vis_h


def clear_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def get_col(name):
    if name in bpy.data.collections:
        return bpy.data.collections[name]
    col = bpy.data.collections.new(name)
    bpy.context.scene.collection.children.link(col)
    return col


def link_obj(obj, col):
    for c in list(obj.users_collection):
        c.objects.unlink(obj)
    col.objects.link(obj)


def load_img(filename):
    path = os.path.join(ASSETS_DIR, filename)
    if not os.path.exists(path):
        raise FileNotFoundError(f"Missing asset: {path}")
    img = bpy.data.images.load(path, check_existing=True)
    img.alpha_mode = "STRAIGHT"
    return img


def make_emissive_mat(name, image_filename, emission_strength=1.0, use_alpha=True, double_sided=True):
    mat = bpy.data.materials.new(name=name)
    if use_alpha and hasattr(mat, "surface_render_method"):
        mat.surface_render_method = "BLENDED"
    mat.use_backface_culling = not double_sided

    nt = mat.node_tree
    nt.nodes.clear()
    out = nt.nodes.new("ShaderNodeOutputMaterial")
    out.location = (500, 0)
    tex = nt.nodes.new("ShaderNodeTexImage")
    tex.image = load_img(image_filename)
    tex.extension = "CLIP"
    tex.location = (-350, 0)
    emis = nt.nodes.new("ShaderNodeEmission")
    emis.inputs["Strength"].default_value = emission_strength
    emis.location = (40, 120)
    nt.links.new(tex.outputs["Color"], emis.inputs["Color"])

    if use_alpha:
        transp = nt.nodes.new("ShaderNodeBsdfTransparent")
        transp.location = (40, -100)
        alpha_mul = nt.nodes.new("ShaderNodeMath")
        alpha_mul.operation = "MULTIPLY"
        alpha_mul.inputs[1].default_value = 1.0
        alpha_mul.name = "AlphaFactor"
        alpha_mul.location = (-40, -280)
        mix = nt.nodes.new("ShaderNodeMixShader")
        mix.location = (280, 0)
        nt.links.new(tex.outputs["Alpha"], alpha_mul.inputs[0])
        nt.links.new(alpha_mul.outputs["Value"], mix.inputs["Fac"])
        nt.links.new(transp.outputs["BSDF"], mix.inputs[1])
        nt.links.new(emis.outputs["Emission"], mix.inputs[2])
        nt.links.new(mix.outputs["Shader"], out.inputs["Surface"])
    else:
        nt.links.new(emis.outputs["Emission"], out.inputs["Surface"])
    return mat


def make_solid_mat(name, color_rgba, emission_strength=2.5):
    mat = bpy.data.materials.new(name=name)
    if hasattr(mat, "surface_render_method"):
        mat.surface_render_method = "BLENDED"
    nt = mat.node_tree
    nt.nodes.clear()
    out = nt.nodes.new("ShaderNodeOutputMaterial")
    out.location = (450, 0)
    transp = nt.nodes.new("ShaderNodeBsdfTransparent")
    transp.location = (0, -100)
    emis = nt.nodes.new("ShaderNodeEmission")
    emis.inputs["Color"].default_value = color_rgba
    emis.inputs["Strength"].default_value = emission_strength
    emis.location = (0, 100)
    mix = nt.nodes.new("ShaderNodeMixShader")
    mix.inputs["Fac"].default_value = color_rgba[3]
    mix.name = "Opacity"
    mix.location = (240, 0)
    nt.links.new(transp.outputs["BSDF"], mix.inputs[1])
    nt.links.new(emis.outputs["Emission"], mix.inputs[2])
    nt.links.new(mix.outputs["Shader"], out.inputs["Surface"])
    return mat


def make_plane_xz(name, width, height, loc, col, mat):
    mesh = bpy.data.meshes.new(name + "_Mesh")
    hw, hh = width * 0.5, height * 0.5
    verts = [(-hw, 0.0, -hh), (hw, 0.0, -hh), (hw, 0.0, hh), (-hw, 0.0, hh)]
    faces = [(0, 1, 2, 3)]
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    uv_layer = mesh.uv_layers.new(name="UVMap")
    uvs = [(0.0, 0.0), (1.0, 0.0), (1.0, 1.0), (0.0, 1.0)]
    for poly in mesh.polygons:
        for li, uv in zip(poly.loop_indices, uvs):
            uv_layer.data[li].uv = uv
    obj = bpy.data.objects.new(name, mesh)
    obj.location = loc
    link_obj(obj, col)
    obj.data.materials.append(mat)
    return obj


def make_image_aspect_plane(name, image_filename, desired_h, loc, col, emission=1.0, use_alpha=True):
    img = load_img(image_filename)
    iw, ih = img.size[0], img.size[1]
    aspect = iw / max(1, ih)
    w = desired_h * aspect
    mat = make_emissive_mat(name + "_Mat", image_filename, emission_strength=emission, use_alpha=use_alpha)
    return make_plane_xz(name, w, desired_h, loc, col, mat), mat


def make_image_fit_box(name, image_filename, max_w, max_h, loc, col, emission=1.0, use_alpha=True):
    img = load_img(image_filename)
    iw, ih = img.size[0], img.size[1]
    aspect = iw / max(1, ih)
    w = max_w
    h = w / aspect
    if h > max_h:
        h = max_h
        w = h * aspect
    mat = make_emissive_mat(name + "_Mat", image_filename, emission_strength=emission, use_alpha=use_alpha)
    return make_plane_xz(name, w, h, loc, col, mat), mat


def make_double_sided_card(name, front_img, back_img, card_h, loc, col, emission=1.08):
    root = bpy.data.objects.new(name, None)
    root.location = loc
    link_obj(root, col)
    aspect = 640.0 / 930.0
    card_w = card_h * aspect
    hw, hh = card_w * 0.5, card_h * 0.5
    thick = 0.015

    m_f = bpy.data.meshes.new(name + "_FrontMesh")
    m_f.from_pydata([(-hw, -thick, -hh), (hw, -thick, -hh), (hw, -thick, hh), (-hw, -thick, hh)], [], [(0, 1, 2, 3)])
    m_f.update()
    uv_f = m_f.uv_layers.new(name="UVMap")
    for poly in m_f.polygons:
        for li, uv in zip(poly.loop_indices, [(0.0, 0.0), (1.0, 0.0), (1.0, 1.0), (0.0, 1.0)]):
            uv_f.data[li].uv = uv
    o_f = bpy.data.objects.new(name + "_Front", m_f)
    o_f.parent = root
    mat_f = make_emissive_mat(name + "_FrontMat", front_img, emission_strength=emission, use_alpha=True, double_sided=False)
    o_f.data.materials.append(mat_f)
    link_obj(o_f, col)

    m_b = bpy.data.meshes.new(name + "_BackMesh")
    m_b.from_pydata([(hw, thick, -hh), (-hw, thick, -hh), (-hw, thick, hh), (hw, thick, hh)], [], [(0, 1, 2, 3)])
    m_b.update()
    uv_b = m_b.uv_layers.new(name="UVMap")
    for poly in m_b.polygons:
        for li, uv in zip(poly.loop_indices, [(0.0, 0.0), (1.0, 0.0), (1.0, 1.0), (0.0, 1.0)]):
            uv_b.data[li].uv = uv
    o_b = bpy.data.objects.new(name + "_Back", m_b)
    o_b.parent = root
    mat_b = make_emissive_mat(name + "_BackMat", back_img, emission_strength=emission, use_alpha=True, double_sided=False)
    o_b.data.materials.append(mat_b)
    link_obj(o_b, col)
    return root, mat_f, mat_b


def set_vis(obj, frame_start, frame_end):
    for f, hidden in [(1, True), (frame_start - 1, True), (frame_start, False), (frame_end, False), (frame_end + 1, True)]:
        if f < 1 or f > TOTAL_FRAMES:
            continue
        obj.hide_render = hidden
        obj.hide_viewport = hidden
        obj.keyframe_insert(data_path="hide_render", frame=f)
        obj.keyframe_insert(data_path="hide_viewport", frame=f)
    for child in obj.children:
        set_vis(child, frame_start, frame_end)


def key_loc(obj, f, val):
    obj.location = val
    obj.keyframe_insert(data_path="location", frame=f)


def key_rot(obj, f, val):
    obj.rotation_euler = val
    obj.keyframe_insert(data_path="rotation_euler", frame=f)


def key_scale(obj, f, val):
    obj.scale = (val, val, val) if isinstance(val, (int, float)) else val
    obj.keyframe_insert(data_path="scale", frame=f)


def key_mat_alpha(mat, node_name, f, val):
    node = mat.node_tree.nodes.get(node_name)
    if node is None:
        return
    if node.type == "MATH":
        node.inputs[1].default_value = val
        node.inputs[1].keyframe_insert(data_path="default_value", frame=f)
    elif node.type == "MIX_SHADER":
        node.inputs["Fac"].default_value = val
        node.inputs["Fac"].keyframe_insert(data_path="default_value", frame=f)


def make_bg_fit(name, img_filename, stage_x, bg_y, col, emission=0.90, zoom=1.22):
    vis_w, vis_h = visible_size_at_y(bg_y)
    img = load_img(img_filename)
    aspect = img.size[0] / max(1, img.size[1])
    h = vis_h * zoom
    w = h * aspect
    if w < vis_w * zoom:
        w = vis_w * zoom
        h = w / aspect
    mat = make_emissive_mat(name + "_Mat", img_filename, emission_strength=emission, use_alpha=False)
    obj = make_plane_xz(name, w, h, (stage_x, bg_y, 0.0), col, mat)
    return obj, mat


def add_sparks(col, stage_x, f_start, f_end, color_rgba, count=22, seed=42):
    rng = random.Random(seed)
    mat = make_solid_mat(f"SparkMat_{seed}", color_rgba, emission_strength=2.8)
    for i in range(count):
        sz = rng.uniform(0.014, 0.030)
        y = rng.uniform(-1.2, 1.0)
        x0 = stage_x + rng.uniform(-1.9, 1.9)
        z0 = rng.uniform(-3.6, 2.2)
        dz = rng.uniform(1.8, 4.4)
        dx = rng.uniform(-0.55, 0.55)
        obj = make_plane_xz(f"Spark_{seed}_{i}", sz, sz * rng.uniform(1.6, 3.0), (x0, y, z0), col, mat)
        set_vis(obj, f_start, f_end)
        key_loc(obj, f_start, (x0, y, z0))
        key_loc(obj, f_end, (x0 + dx, y, z0 + dz))
        key_rot(obj, f_start, (0.0, rng.uniform(-0.35, 0.35), 0.0))


def add_sfx(seq, name, filepath, start_frame, volume=0.75, end_frame=None):
    if not os.path.exists(filepath):
        return
    try:
        ch = len([s for s in seq.strips]) % 8 + 1
        st = seq.strips.new_sound(name=name, filepath=filepath, channel=ch, frame_start=start_frame)
        st.volume = volume
        if end_frame is not None and st.frame_final_end > end_frame:
            st.frame_final_end = end_frame
    except Exception as e:
        print(f"[WARN] Could not add SFX {name}: {e}")


def build_ad():
    clear_scene()
    scene = bpy.context.scene
    scene.render.fps = FPS
    scene.frame_start = 1
    scene.frame_end = TOTAL_FRAMES

    cam_data = bpy.data.cameras.new("MainCam")
    cam_data.lens = CAM_LENS
    cam_data.sensor_fit = "VERTICAL"
    cam_data.sensor_height = SENSOR_H
    cam_data.clip_start = 0.1
    cam_data.clip_end = 100.0
    cam = bpy.data.objects.new("MainCam", cam_data)
    cam.location = (0.0, CAM_Y, 0.0)
    cam.rotation_euler = (math.pi * 0.5, 0.0, 0.0)
    bpy.context.scene.collection.objects.link(cam)
    scene.camera = cam

    world = bpy.data.worlds.new("World")
    scene.world = world
    bg_node = world.node_tree.nodes.get("Background")
    if bg_node:
        bg_node.inputs[0].default_value = (0.015, 0.008, 0.025, 1.0)
        bg_node.inputs[1].default_value = 0.5

    SX_HOOK = 0.0     # f001 - f078
    SX_HH = 20.0      # f079 - f195 (Hồng Hưng Xã)
    SX_DA = 40.0      # f196 - f306 (Đông Anh Xã)
    SX_GIRL = 60.0    # f307 - f390 (Mỹ Nữ SSR)
    SX_FAN = 80.0     # f391 - f468 (Cốt truyện & hàng trăm thẻ tướng)
    SX_END = 100.0    # f469 - f540 (End Card CTA)

    # ==========================================================================
    # SCENE 1: HOOK — HƯƠNG CẢNG VỀ ĐÊM | TRẦN HẠO NAM (JEAN + KATANA) & HẠT TIÊU
    # ==========================================================================
    c1 = get_col("S1_Hook")
    bg1, _ = make_bg_fit("BG_Hook", "bg_hk_night.jpg", SX_HOOK, 2.4, c1, emission=0.92)
    set_vis(bg1, 1, 78)
    add_sparks(c1, SX_HOOK, 1, 78, (1.0, 0.35, 0.65, 0.85), count=18, seed=11)
    add_sparks(c1, SX_HOOK, 1, 78, (1.0, 0.84, 0.28, 0.90), count=16, seed=12)

    # Pair Hạt Tiêu (left) & Trần Hạo Nam denim + katana (right)!
    h_hat, _ = make_image_aspect_plane("Hook_HatTieu", "cutout_hattieu_qipao.png", 4.9, (SX_HOOK - 0.82, -0.3, -0.15), c1, emission=1.06)
    h_thn, _ = make_image_aspect_plane("Hook_THN", "cutout_haonam.png", 4.25, (SX_HOOK + 0.72, -0.1, 0.05), c1, emission=1.08)
    set_vis(h_hat, 1, 78)
    set_vis(h_thn, 1, 78)
    key_loc(h_hat, 1, (SX_HOOK - 2.2, -0.3, -0.35))
    key_loc(h_hat, 20, (SX_HOOK - 0.78, -0.3, -0.12))
    key_loc(h_hat, 78, (SX_HOOK - 0.72, -0.3, -0.05))
    key_loc(h_thn, 1, (SX_HOOK + 2.3, -0.1, -0.15))
    key_loc(h_thn, 20, (SX_HOOK + 0.68, -0.1, 0.08))
    key_loc(h_thn, 78, (SX_HOOK + 0.62, -0.1, 0.14))

    hook_txt, _ = make_image_fit_box("Txt_Hook", "txt_hook.png", 2.95, 1.02, (SX_HOOK, -2.0, -1.96), c1, emission=1.18)
    set_vis(hook_txt, 1, 78)
    key_scale(hook_txt, 1, 0.05)
    key_scale(hook_txt, 14, 1.06)
    key_scale(hook_txt, 22, 1.0)
    key_scale(hook_txt, 78, 1.03)

    # ==========================================================================
    # SCENE 2: HỒNG HƯNG XÃ — 4 THẺ (HẠO NAM, THÁI TỬ, ĐẠI PHI, ĐẦU BỰ)
    # ==========================================================================
    c2 = get_col("S2_HongHung")
    bg2, _ = make_bg_fit("BG_HH", "bg_hk_alley.jpg", SX_HH, 2.5, c2, emission=0.84)
    set_vis(bg2, 79, 195)
    add_sparks(c2, SX_HH, 79, 195, (1.0, 0.72, 0.20, 0.94), count=26, seed=21)
    add_sparks(c2, SX_HH, 79, 195, (1.0, 0.28, 0.18, 0.90), count=16, seed=22)

    sh_hh, shh_mat = make_image_aspect_plane("Shock_HH", "fx_shock_gold.png", 5.8, (SX_HH, 0.5, 0.3), c2, emission=1.9)
    set_vis(sh_hh, 102, 155)
    key_scale(sh_hh, 102, 0.08)
    key_scale(sh_hh, 118, 1.35)
    key_scale(sh_hh, 154, 1.95)
    key_mat_alpha(shh_mat, "AlphaFactor", 102, 0.0)
    key_mat_alpha(shh_mat, "AlphaFactor", 112, 0.95)
    key_mat_alpha(shh_mat, "AlphaFactor", 154, 0.0)

    hh_specs = [
        ("HH_HaoNam", "card_haonam_ur.png", -0.82, 1.48, 86, 108, 0.06),
        ("HH_ThaiTu", "card_thaitu_ur.png", 0.82, 1.48, 94, 116, -0.06),
        ("HH_DaiPhi", "card_daiphi_ur.png", -0.82, -0.68, 102, 124, 0.05),
        ("HH_DauBu", "card_daubu_boxer_ssr.png", 0.82, -0.68, 110, 132, -0.05),
    ]
    for nm, img_nm, ox, oz, f_in, f_flip, tilt in hh_specs:
        fc, _, _ = make_double_sided_card(nm, img_nm, "card_back_hd.png", 2.08, (SX_HH + ox, -0.5, oz), c2, emission=1.10)
        set_vis(fc, 79, 195)
        key_loc(fc, 79, (SX_HH + ox * 2.6, 1.8, oz + 0.5))
        key_rot(fc, 79, (0.0, 0.0, math.pi))
        key_scale(fc, 79, 0.35)
        key_loc(fc, f_in + 10, (SX_HH + ox, -0.55, oz))
        key_rot(fc, f_in + 10, (0.0, 0.0, math.pi))
        key_scale(fc, f_in + 10, 1.0)
        key_rot(fc, f_flip, (0.0, tilt, 0.0))
        key_scale(fc, f_flip, 1.08)
        key_scale(fc, f_flip + 7, 1.0)
        key_loc(fc, 195, (SX_HH + ox * 1.02, -0.65, oz + 0.05))

    hh_txt, _ = make_image_fit_box("Txt_HH", "txt_honghung.png", 2.96, 0.88, (SX_HH, -2.0, -2.14), c2, emission=1.22)
    set_vis(hh_txt, 86, 195)
    key_scale(hh_txt, 86, 0.1)
    key_scale(hh_txt, 96, 1.06)
    key_scale(hh_txt, 104, 1.0)

    # ==========================================================================
    # SCENE 3: ĐÔNG ANH XÃ — 3 THẺ (QUẠ ĐEN, TIẾU DIỆN HỔ, DIỆU DƯƠNG)
    # ==========================================================================
    c3 = get_col("S3_DongAnh")
    bg3, _ = make_bg_fit("BG_DA", "bg_hk_stage.jpg", SX_DA, 2.5, c3, emission=0.80)
    set_vis(bg3, 196, 306)
    add_sparks(c3, SX_DA, 196, 306, (0.78, 0.36, 1.0, 0.94), count=26, seed=31)
    add_sparks(c3, SX_DA, 196, 306, (1.0, 0.28, 0.22, 0.92), count=18, seed=32)

    sh_da, sda_mat = make_image_aspect_plane("Shock_DA", "fx_shock_red.png", 5.8, (SX_DA, 0.4, 0.35), c3, emission=1.95)
    set_vis(sh_da, 222, 268)
    key_scale(sh_da, 222, 0.08)
    key_scale(sh_da, 232, 1.35)
    key_scale(sh_da, 267, 1.95)
    key_mat_alpha(sda_mat, "AlphaFactor", 222, 0.0)
    key_mat_alpha(sda_mat, "AlphaFactor", 228, 0.95)
    key_mat_alpha(sda_mat, "AlphaFactor", 267, 0.0)

    # Đông Anh Ngũ Hổ — 3 top + 2 bottom, ZERO overlap, ALL 5 faces & names 100% visible!
    da_specs = [
        ("DA_QuaDen", "card_quaden_ur.png", -1.04, 0.0, 1.34, 0.06, 1.48, 206, 222),
        ("DA_DieuDuong", "card_dieuduong_ur.png", 0.0, -0.35, 1.42, 0.0, 1.56, 214, 230),
        ("DA_TieuDien", "card_tieudienho_ssr.png", 1.04, 0.0, 1.34, -0.06, 1.48, 210, 226),
        ("DA_KimMao", "card_kimmaoho_ur.png", -0.78, 0.0, -0.54, 0.05, 1.64, 218, 234),
        ("DA_CamLong", "card_camlongho_ur.png", 0.78, 0.0, -0.54, -0.05, 1.64, 222, 238),
    ]
    for nm, img_nm, ox, oy, oz, tilt, ch, f_in, f_flip in da_specs:
        fc, _, _ = make_double_sided_card(nm, img_nm, "card_back_hd.png", ch, (SX_DA + ox, oy, oz), c3, emission=1.10)
        set_vis(fc, 196, 306)
        key_loc(fc, 196, (SX_DA + ox * 2.5, 2.0, oz + 0.8))
        key_rot(fc, 196, (0.0, 0.0, -math.pi))
        key_scale(fc, 196, 0.35)
        key_loc(fc, f_in, (SX_DA + ox, oy, oz))
        key_rot(fc, f_in, (0.0, 0.0, -math.pi))
        key_scale(fc, f_in, 1.0)
        key_rot(fc, f_flip, (0.0, tilt, 0.0))
        key_scale(fc, f_flip, 1.09)
        key_scale(fc, f_flip + 8, 1.0)
        key_loc(fc, 306, (SX_DA + ox * 1.02, oy - 0.15, oz + 0.06))

    da_txt, _ = make_image_fit_box("Txt_DA", "txt_donganh.png", 2.96, 0.88, (SX_DA, -2.0, -2.14), c3, emission=1.22)
    set_vis(da_txt, 206, 306)
    key_scale(da_txt, 206, 0.1)
    key_scale(da_txt, 216, 1.06)
    key_scale(da_txt, 224, 1.0)

    # ==========================================================================
    # SCENE 4: MỸ NỮ SSR — HÂN HÂN & HẠT TIÊU POP-OUT
    # ==========================================================================
    c4 = get_col("S4_Beauty_SSR")
    bg4, _ = make_bg_fit("BG_Girl", "bg_hk_night.jpg", SX_GIRL, 2.5, c4, emission=0.84)
    set_vis(bg4, 307, 390)
    add_sparks(c4, SX_GIRL, 307, 390, (1.0, 0.35, 0.72, 0.94), count=24, seed=41)
    add_sparks(c4, SX_GIRL, 307, 390, (0.30, 0.90, 1.0, 0.92), count=20, seed=42)

    cg_han, _, _ = make_double_sided_card("Card_HanHan_S4", "card_hanhan_ssr.png", "card_back_hd.png", 2.28, (SX_GIRL - 0.86, -0.35, 1.15), c4)
    cg_hat, _, _ = make_double_sided_card("Card_HatTieu_S4", "card_hattieu_ssr.png", "card_back_hd.png", 2.28, (SX_GIRL + 0.86, -0.35, 1.15), c4)
    for fc, ox, rot_y in [(cg_han, -0.86, 0.10), (cg_hat, 0.86, -0.10)]:
        set_vis(fc, 307, 390)
        key_loc(fc, 307, (SX_GIRL + ox * 2.2, 1.6, 1.6))
        key_rot(fc, 307, (0.0, 0.0, math.pi))
        key_loc(fc, 322, (SX_GIRL + ox, -0.35, 1.15))
        key_rot(fc, 322, (0.0, 0.0, math.pi))
        key_rot(fc, 335, (0.0, rot_y, 0.0))
        key_scale(fc, 335, 1.06)
        key_scale(fc, 343, 1.0)

    sh_p, shp_mat = make_image_aspect_plane("Shock_Pink_S4", "fx_shock_pink.png", 4.4, (SX_GIRL - 0.8, 0.1, 1.1), c4, emission=1.9)
    sh_c, shc_mat = make_image_aspect_plane("Shock_Cyan_S4", "fx_shock_cyan.png", 4.4, (SX_GIRL + 0.8, 0.1, 1.1), c4, emission=1.9)
    for sh_obj, sh_m in [(sh_p, shp_mat), (sh_c, shc_mat)]:
        set_vis(sh_obj, 325, 362)
        key_scale(sh_obj, 325, 0.08)
        key_scale(sh_obj, 334, 1.25)
        key_scale(sh_obj, 361, 1.85)
        key_mat_alpha(sh_m, "AlphaFactor", 325, 0.0)
        key_mat_alpha(sh_m, "AlphaFactor", 331, 0.95)
        key_mat_alpha(sh_m, "AlphaFactor", 361, 0.0)

    p_han, _ = make_image_aspect_plane("Pop_Han_S4", "cutout_hanhan_glam.png", 4.15, (SX_GIRL - 0.78, -0.85, -0.95), c4, emission=1.08)
    p_hat, _ = make_image_aspect_plane("Pop_Hat_S4", "cutout_hattieu_qipao.png", 4.10, (SX_GIRL + 0.78, -0.85, -0.95), c4, emission=1.08)
    set_vis(p_han, 328, 390)
    set_vis(p_hat, 328, 390)
    key_loc(p_han, 328, (SX_GIRL - 0.88, -0.85, -2.8))
    key_loc(p_han, 342, (SX_GIRL - 0.76, -0.85, -0.95))
    key_loc(p_hat, 328, (SX_GIRL + 0.88, -0.85, -2.8))
    key_loc(p_hat, 342, (SX_GIRL + 0.76, -0.85, -0.95))

    b_txt, _ = make_image_fit_box("Txt_Beauty_S4", "txt_beauty.png", 2.95, 0.78, (SX_GIRL, -2.0, -2.18), c4, emission=1.2)
    set_vis(b_txt, 330, 390)
    key_scale(b_txt, 330, 0.1)
    key_scale(b_txt, 338, 1.05)
    key_scale(b_txt, 346, 0.98)

    # ==========================================================================
    # SCENE 5: FAN 5 THẺ — BÁM SÁT CỐT TRUYỆN, HÀNG TRĂM THẺ TƯỚNG ĐA DẠNG
    # ==========================================================================
    c5 = get_col("S5_Fan_Showcase")
    bg5, _ = make_bg_fit("BG_Fan", "bg_hk_night.jpg", SX_FAN, 2.8, c5, emission=0.76)
    set_vis(bg5, 391, 468)
    add_sparks(c5, SX_FAN, 391, 468, (1.0, 0.85, 0.28, 0.95), count=28, seed=51)

    sh_fan, shf_mat = make_image_aspect_plane("Shock_Fan", "fx_shock_gold.png", 6.2, (SX_FAN, 0.9, 0.3), c5, emission=1.45)
    set_vis(sh_fan, 391, 468)
    key_rot(sh_fan, 391, (0.0, 0.0, 0.0))
    key_rot(sh_fan, 468, (0.0, 1.1, 0.0))
    key_mat_alpha(shf_mat, "AlphaFactor", 391, 0.18)
    key_mat_alpha(shf_mat, "AlphaFactor", 408, 0.72)
    key_mat_alpha(shf_mat, "AlphaFactor", 468, 0.45)

    # 2 Mysterious Neon-Rimmed Silhouettes (Xa Bảo Sơn & Gà Rừng) clearly visible above the card fan!
    sil_xbs, sxb_mat = make_image_aspect_plane("Sil_XaBaoSon", "sil_xabaoson.png", 1.85, (SX_FAN - 1.02, -0.45, 2.15), c5, emission=1.25)
    sil_gr, sgr_mat = make_image_aspect_plane("Sil_GaRung", "sil_garung.png", 1.85, (SX_FAN + 1.02, -0.45, 2.15), c5, emission=1.25)
    for so, sm, sx_off in [(sil_xbs, sxb_mat, -0.96), (sil_gr, sgr_mat, 0.96)]:
        set_vis(so, 391, 468)
        key_loc(so, 391, (SX_FAN + sx_off * 1.40, -0.45, 1.85))
        key_loc(so, 415, (SX_FAN + sx_off, -0.45, 2.22))
        key_loc(so, 468, (SX_FAN + sx_off * 0.96, -0.45, 2.30))
        key_mat_alpha(sm, "AlphaFactor", 391, 0.0)
        key_mat_alpha(sm, "AlphaFactor", 412, 0.96)
        key_mat_alpha(sm, "AlphaFactor", 468, 0.98)

    fan_specs = [
        ("Fan_QuaDen", "card_quaden_ur.png", -1.42, 0.65, -0.25, 0.38, 2.25),
        ("Fan_HanHan", "card_hanhan_ssr.png", -0.82, 0.15, 0.25, 0.20, 2.45),
        ("Fan_HaoNam", "card_haonam_ur.png", 0.00, -0.35, 0.50, 0.0, 2.75),
        ("Fan_HatTieu", "card_hattieu_ssr.png", 0.82, 0.15, 0.25, -0.20, 2.45),
        ("Fan_DieuDuong", "card_dieuduong_ur.png", 1.42, 0.65, -0.25, -0.38, 2.25),
    ]
    for nm, img_nm, ox, oy, oz, ry, ch in fan_specs:
        fc, _, _ = make_double_sided_card(nm, img_nm, "card_back_hd.png", ch, (SX_FAN, 0.5, -1.8), c5, emission=1.08)
        set_vis(fc, 391, 468)
        key_loc(fc, 391, (SX_FAN, 0.5, -1.2))
        key_rot(fc, 391, (0.0, 0.0, math.pi * 0.5))
        key_scale(fc, 391, 0.45)
        key_loc(fc, 412, (SX_FAN + ox, oy, oz))
        key_rot(fc, 412, (0.0, -ry * 0.65, ry * 0.25))
        key_scale(fc, 412, 1.0)
        key_loc(fc, 468, (SX_FAN + ox * 1.04, oy - 0.20, oz + 0.12))

    st_txt, _ = make_image_fit_box("Txt_Story", "txt_story_cards.png", 2.96, 0.96, (SX_FAN, -2.0, -2.08), c5, emission=1.22)
    set_vis(st_txt, 395, 468)
    key_scale(st_txt, 395, 0.08)
    key_scale(st_txt, 405, 1.08)
    key_scale(st_txt, 414, 0.98)
    key_scale(st_txt, 440, 1.05)
    key_scale(st_txt, 468, 1.0)

    # ==========================================================================
    # SCENE 6: END CARD / CTA (NO GACHA / NO GIFTCODE CLAIMS)
    # ==========================================================================
    c6 = get_col("S6_EndCard")
    bg6, _ = make_bg_fit("BG_End", "bg_hk_night.jpg", SX_END, 2.8, c6, emission=0.58)
    set_vis(bg6, 469, 540)
    add_sparks(c6, SX_END, 469, 540, (1.0, 0.82, 0.28, 0.92), count=22, seed=61)

    sh_end, she_mat = make_image_aspect_plane("Shock_End", "fx_shock_gold.png", 5.8, (SX_END, 0.9, 0.7), c6, emission=1.15)
    set_vis(sh_end, 469, 540)
    key_rot(sh_end, 469, (0.0, 0.0, 0.0))
    key_rot(sh_end, 540, (0.0, 0.75, 0.0))
    key_mat_alpha(she_mat, "AlphaFactor", 469, 0.45)

    end_h, _ = make_image_aspect_plane("End_HanHan", "cutout_hanhan_red.png", 5.2, (SX_END - 1.25, 0.2, -0.85), c6, emission=0.92)
    end_t, _ = make_image_aspect_plane("End_HatTieu", "cutout_hattieu_party.png", 5.1, (SX_END + 1.25, 0.2, -0.85), c6, emission=0.92)
    set_vis(end_h, 469, 540)
    set_vis(end_t, 469, 540)

    title_obj, _ = make_image_fit_box("End_Title", "txt_title_main.png", 2.95, 1.35, (SX_END, -1.8, 1.35), c6, emission=1.25)
    sub_obj, _ = make_image_fit_box("End_Sub", "txt_sub_end.png", 2.90, 0.52, (SX_END, -1.8, 0.45), c6, emission=1.15)
    cta_obj, _ = make_image_fit_box("End_CTA", "cta_button.png", 2.82, 0.72, (SX_END, -2.0, -1.25), c6, emission=1.25)
    tag_obj, _ = make_image_fit_box("End_Tag", "txt_end_tag.png", 2.75, 0.48, (SX_END, -2.0, -2.08), c6, emission=1.18)

    for obj, f0, f1 in [(title_obj, 469, 482), (sub_obj, 474, 486), (cta_obj, 480, 492), (tag_obj, 484, 496)]:
        set_vis(obj, 469, 540)
        key_scale(obj, f0, 0.08)
        key_scale(obj, f1, 1.08)
        key_scale(obj, f1 + 6, 1.0)

    key_scale(cta_obj, 505, 1.07)
    key_scale(cta_obj, 515, 0.98)
    key_scale(cta_obj, 526, 1.07)
    key_scale(cta_obj, 536, 1.0)

    # Fade curtain
    fade_mat = make_solid_mat("FadeBlack", (0.0, 0.0, 0.0, 0.0), emission_strength=0.0)
    fade_curtain = make_plane_xz("FadeCurtain", 20.0, 20.0, (0.0, CAM_Y + 2.0, 0.0), bpy.context.scene.collection, fade_mat)
    fade_curtain.parent = cam
    fade_curtain.location = (0.0, 0.0, -2.0)
    fade_curtain.rotation_euler = (-math.pi * 0.5, 0.0, 0.0)
    key_mat_alpha(fade_mat, "Opacity", 1, 1.0)
    key_mat_alpha(fade_mat, "Opacity", 8, 0.0)
    key_mat_alpha(fade_mat, "Opacity", 530, 0.0)
    key_mat_alpha(fade_mat, "Opacity", 540, 1.0)

    # ==========================================================================
    # CAMERA CHOREOGRAPHY + MICRO SHAKE ON IMPACTS
    # ==========================================================================
    cam_keys = [
        (1, (SX_HOOK, CAM_Y, 0.0)),
        (78, (SX_HOOK, CAM_Y + 0.65, 0.10)),
        # S2: Hồng Hưng
        (79, (SX_HH, CAM_Y, 0.0)),
        (110, (SX_HH, CAM_Y + 0.45, 0.05)),
        (114, (SX_HH + 0.14, CAM_Y + 0.72, -0.09)),
        (117, (SX_HH - 0.11, CAM_Y + 0.68, 0.07)),
        (120, (SX_HH, CAM_Y + 0.55, 0.0)),
        (195, (SX_HH, CAM_Y + 0.85, 0.05)),
        # S3: Đông Anh
        (196, (SX_DA, CAM_Y, 0.0)),
        (228, (SX_DA, CAM_Y + 0.48, 0.05)),
        (232, (SX_DA - 0.16, CAM_Y + 0.78, 0.10)),
        (235, (SX_DA + 0.13, CAM_Y + 0.72, -0.08)),
        (238, (SX_DA, CAM_Y + 0.58, 0.0)),
        (306, (SX_DA, CAM_Y + 0.86, 0.06)),
        # S4: Mỹ nữ SSR
        (307, (SX_GIRL, CAM_Y, 0.0)),
        (332, (SX_GIRL + 0.12, CAM_Y + 0.62, -0.06)),
        (335, (SX_GIRL, CAM_Y + 0.55, 0.0)),
        (390, (SX_GIRL, CAM_Y + 0.82, 0.04)),
        # S5: Fan 5 thẻ
        (391, (SX_FAN, CAM_Y + 0.65, 0.0)),
        (468, (SX_FAN, CAM_Y - 0.15, 0.12)),
        # S6: End Card
        (469, (SX_END, CAM_Y + 0.25, 0.0)),
        (540, (SX_END, CAM_Y + 0.65, 0.04)),
    ]
    for f, pos in cam_keys:
        key_loc(cam, f, pos)

    cut_frames = {78, 195, 306, 390, 468}
    anim = cam.animation_data
    if anim and anim.action:
        for layer in anim.action.layers:
            for strip in layer.strips:
                for cb in strip.channelbags:
                    for fc in cb.fcurves:
                        if fc.data_path == "location":
                            for kp in fc.keyframe_points:
                                if int(round(kp.co.x)) in cut_frames:
                                    kp.interpolation = "CONSTANT"

    # ==========================================================================
    # AUDIO SFX TIMELINE
    # ==========================================================================
    if not scene.sequence_editor:
        scene.sequence_editor_create()
    seq = scene.sequence_editor
    add_sfx(seq, "Ad_BGM_Full", INTRO_WAV, 1, volume=0.72, end_frame=540)
    # Smooth fade-out on the last 1.0s (f510 -> f540)
    for st in seq.strips:
        if st.name == "Ad_BGM_Full":
            st.volume = 0.72
            st.keyframe_insert(data_path="volume", frame=510)
            st.volume = 0.0
            st.keyframe_insert(data_path="volume", frame=540)
    add_sfx(seq, "Hook_Charge", os.path.join(SFX_DIR, "SFX_Charge_01.wav"), 1, volume=0.52)
    add_sfx(seq, "HH_Charge", os.path.join(SFX_DIR, "SFX_Charge_02.wav"), 84, volume=0.48)
    add_sfx(seq, "HH_Aura", os.path.join(SFX_DIR, "SFX_Aura_01.wav"), 108, volume=0.68)
    add_sfx(seq, "HH_Hit", os.path.join(SFX_DIR, "SFX_Hit_01.wav"), 114, volume=0.68)
    add_sfx(seq, "HH_Buff", os.path.join(SFX_DIR, "SFX_Buff_01.wav"), 124, volume=0.68)
    add_sfx(seq, "DA_Dark", os.path.join(SFX_DIR, "SFX_DarkMagic_01.wav"), 200, volume=0.64)
    add_sfx(seq, "DA_Slam", os.path.join(SFX_DIR, "SFX_Explode_04.wav"), 228, volume=0.74)
    add_sfx(seq, "DA_Hit", os.path.join(SFX_DIR, "SFX_Hit_01.wav"), 234, volume=0.68)
    add_sfx(seq, "Girl_Charge", os.path.join(SFX_DIR, "SFX_Charge_02.wav"), 310, volume=0.48)
    add_sfx(seq, "Girl_Buff", os.path.join(SFX_DIR, "SFX_Buff_03.wav"), 332, volume=0.72)
    add_sfx(seq, "Fan_Firework", os.path.join(SFX_DIR, "SFX_Firework_01.wav"), 396, volume=0.70)
    add_sfx(seq, "End_Aura", os.path.join(SFX_DIR, "SFX_Aura_01.wav"), 472, volume=0.64)

    # ==========================================================================
    # RENDER SETTINGS
    # ==========================================================================
    scene.render.engine = "BLENDER_EEVEE"
    if hasattr(scene, "eevee") and hasattr(scene.eevee, "taa_render_samples"):
        scene.eevee.taa_render_samples = 8
    scene.render.resolution_x = RES_X
    scene.render.resolution_y = RES_Y
    scene.render.resolution_percentage = 100
    scene.render.dither_intensity = 0.0

    scene.view_settings.view_transform = "Standard"
    scene.view_settings.look = "Medium High Contrast" if "Medium High Contrast" in [
        i.identifier for i in scene.view_settings.bl_rna.properties["look"].enum_items
    ] else "None"

    if hasattr(scene.render.image_settings, "media_type"):
        try:
            scene.render.image_settings.media_type = "VIDEO"
        except Exception:
            pass
    scene.render.image_settings.file_format = "FFMPEG"
    scene.render.ffmpeg.format = "MPEG4"
    scene.render.ffmpeg.codec = "H264"
    scene.render.ffmpeg.constant_rate_factor = "HIGH"
    scene.render.ffmpeg.ffmpeg_preset = "GOOD"
    scene.render.ffmpeg.audio_codec = "AAC"
    scene.render.ffmpeg.audio_bitrate = 128
    scene.render.filepath = VIDEO_OUT

    scene.frame_set(1)
    bpy.ops.file.pack_all()
    bpy.context.preferences.filepaths.save_version = 0
    bpy.ops.wm.save_as_mainfile(filepath=BLEND_OUT)
    print(f"SUCCESS: Saved V2 Blender ad master to {BLEND_OUT}")


if __name__ == "__main__":
    build_ad()
