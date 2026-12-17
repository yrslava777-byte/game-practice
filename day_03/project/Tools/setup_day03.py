"""Run once inside the compiled Unreal Editor using the Output Log Python mode."""

from pathlib import Path
import unreal

SPRITES = "/Game/Sprites"
INPUT = "/Game/Input"
BP = "/Game/Blueprints"
MAP = "/Game/Maps/Day03"
ASSETS = unreal.EditorAssetLibrary
TOOLS = unreal.AssetToolsHelpers.get_asset_tools()
FRAMES = {"Idle": (4, 5), "Run": (6, 12), "Jump": (4, 10),
          "Fall": (4, 9), "Death": (4, 8)}


def asset(name, folder, kind, factory):
    path = f"{folder}/{name}"
    result = ASSETS.load_asset(path) if ASSETS.does_asset_exist(path) else TOOLS.create_asset(
        name, folder, kind, factory
    )
    if result is None:
        raise RuntimeError(f"Could not create {path}")
    return result


def import_texture(file):
    folder = SPRITES + "/Source"
    path = f"{folder}/{file.stem}"
    if not ASSETS.does_asset_exist(path):
        task = unreal.AssetImportTask()
        task.set_editor_property("filename", str(file))
        task.set_editor_property("destination_path", folder)
        task.set_editor_property("automated", True)
        task.set_editor_property("save", False)
        TOOLS.import_asset_tasks([task])
    texture = ASSETS.load_asset(path)
    if texture is None:
        raise RuntimeError(f"Texture import failed: {file}")
    for name, value in {
        "compression_settings": unreal.TextureCompressionSettings.TC_EDITOR_ICON,
        "filter": unreal.TextureFilter.TF_NEAREST,
        "mip_gen_settings": unreal.TextureMipGenSettings.TMGS_NO_MIPMAPS,
        "srgb": True, "never_stream": True,
    }.items():
        texture.set_editor_property(name, value)
    return texture


def make_sprite(file):
    texture = import_texture(file)
    name = file.stem.replace("T_", "SPR_", 1)
    sprite = asset(name, SPRITES, unreal.PaperSprite, unreal.PaperSpriteFactory())
    sprite.set_editor_property("source_texture", texture)
    sprite.set_editor_property("source_uv", unreal.Vector2D(0, 0))
    sprite.set_editor_property("source_dimension", unreal.Vector2D(32, 32))
    sprite.set_editor_property("pixels_per_unreal_unit", 1.0)
    sprite.set_editor_property("pivot_mode", unreal.SpritePivotMode.BOTTOM_CENTER)
    return sprite


def make_flipbooks(source):
    books = {}
    for state, (count, fps) in FRAMES.items():
        book = asset(f"FB_{state}", SPRITES, unreal.PaperFlipbook, unreal.PaperFlipbookFactory())
        keys = []
        for i in range(1, count + 1):
            frame = unreal.PaperFlipbookKeyFrame()
            frame.set_editor_property("sprite", make_sprite(source / f"T_Hero_{state}_{i:02}.png"))
            frame.set_editor_property("frame_run", 1)
            keys.append(frame)
        book.set_editor_property("frames_per_second", fps)
        book.set_editor_property("key_frames", keys)
        books[state] = book
    return books


def data_asset(name, kind):
    factory = unreal.DataAssetFactory()
    factory.set_editor_property("data_asset_class", kind)
    return asset(name, INPUT, kind, factory)


def key_mapping(action, name, modifiers=()):
    key = unreal.Key()
    key.set_editor_property("key_name", name)
    mapping = unreal.EnhancedActionKeyMapping()
    mapping.set_editor_property("action", action)
    mapping.set_editor_property("key", key)
    mapping.set_editor_property("modifiers", list(modifiers))
    return mapping


def make_input():
    move = data_asset("IA_Move", unreal.InputAction)
    move.set_editor_property("value_type", unreal.InputActionValueType.AXIS2D)
    jump = data_asset("IA_Jump", unreal.InputAction)
    jump.set_editor_property("value_type", unreal.InputActionValueType.BOOLEAN)
    context = data_asset("IMC_Default", unreal.InputMappingContext)
    negate = unreal.new_object(unreal.InputModifierNegate, outer=context)
    context.set_editor_property("mappings", [
        key_mapping(move, "D"),
        key_mapping(move, "A", [negate]),
        key_mapping(move, "Right"),
        key_mapping(move, "Left", [negate]),
        key_mapping(jump, "SpaceBar"),
    ])
    return context, move, jump


def blueprint(name, parent, values):
    path = f"{BP}/{name}"
    library = unreal.BlueprintEditorLibrary
    bp = ASSETS.load_asset(path) if ASSETS.does_asset_exist(path) else (
        library.create_blueprint_asset_with_parent(path, parent)
    )
    if bp is None:
        raise RuntimeError(f"Could not create {path}")
    library.compile_blueprint(bp)
    kind = library.generated_class(bp)
    defaults = unreal.get_default_object(kind)
    defaults.modify()
    for name, value in values.items():
        defaults.set_editor_property(name, value)
    if not ASSETS.save_loaded_asset(bp, only_if_is_dirty=False):
        raise RuntimeError(f"Could not save {path}")
    return kind


def make_level(mode, prop, sprite):
    editor = unreal.get_editor_subsystem(unreal.LevelEditorSubsystem)
    actors = unreal.get_editor_subsystem(unreal.EditorActorSubsystem)
    if not editor.new_level(MAP, is_partitioned_world=False):
        raise RuntimeError(f"Could not create {MAP}")
    world = unreal.get_editor_subsystem(unreal.UnrealEditorSubsystem).get_editor_world()
    world.get_world_settings().set_editor_property("default_game_mode", mode)
    floor = actors.spawn_actor_from_object(
        unreal.load_asset("/Engine/BasicShapes/Cube.Cube"), unreal.Vector(450, 0, -50)
    )
    floor.set_actor_label("Floor")
    floor.set_actor_scale3d(unreal.Vector(18, 3, 1))
    floor.get_editor_property("static_mesh_component").set_collision_profile_name("BlockAll")
    actors.spawn_actor_from_class(unreal.PlayerStart, unreal.Vector(-100, 0, 135))
    actors.spawn_actor_from_class(unreal.DirectionalLight, unreal.Vector(0, 0, 300),
                                  unreal.Rotator(-45, -30, 0))
    decoration = actors.spawn_actor_from_class(prop, unreal.Vector(480, 0, 0))
    decoration.set_editor_property("sprite_asset", sprite)
    decoration.set_actor_label("PaperProp")
    decoration.get_editor_property("sprite_component").set_sprite(sprite)
    if not editor.save_current_level():
        raise RuntimeError(f"Could not save {MAP}")


def main():
    if ASSETS.does_asset_exist(MAP):
        raise RuntimeError("Day03 already exists. The script will not replace your level.")
    hero_parent = unreal.load_class(None, "/Script/PaperPractice.PaperHero")
    mode_parent = unreal.load_class(None, "/Script/PaperPractice.PaperGameMode")
    prop_parent = unreal.load_class(None, "/Script/PaperPractice.PaperProp")
    if not all((hero_parent, mode_parent, prop_parent)):
        raise RuntimeError("Compile the PaperPractice editor target before creating assets.")
    for directory in (SPRITES, INPUT, BP, "/Game/Maps"):
        ASSETS.make_directory(directory)
    source = Path(__file__).resolve().parents[1] / "ArtSource"
    books = make_flipbooks(source)
    context, move, jump = make_input()
    hero = blueprint("BP_PaperHero", hero_parent, {
        "default_context": context, "move_action": move, "jump_action": jump,
        **{state.lower() + "_flipbook": book for state, book in books.items()},
    })
    sprite = make_sprite(source / "T_DirectionSign.png")
    runtime_prop = blueprint("BP_RuntimeProp", prop_parent, {"sprite_asset": sprite})
    mode = blueprint("BP_PaperGameMode", mode_parent, {
        "default_pawn_class": hero, "runtime_prop_class": runtime_prop,
    })
    for directory in (SPRITES, INPUT):
        if not ASSETS.save_directory(directory):
            raise RuntimeError(f"Could not save {directory}")
    make_level(mode, prop_parent, sprite)
    unreal.log("Day03 created. Set Game Default Map to /Game/Maps/Day03 and verify Play.")


if __name__ == "__main__":
    main()
