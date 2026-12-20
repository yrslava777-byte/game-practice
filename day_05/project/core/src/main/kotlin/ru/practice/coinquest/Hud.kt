package ru.practice.coinquest

import com.badlogic.gdx.Gdx
import com.badlogic.gdx.graphics.Color
import com.badlogic.gdx.graphics.Pixmap
import com.badlogic.gdx.graphics.Texture
import com.badlogic.gdx.graphics.g2d.PixmapPacker
import com.badlogic.gdx.graphics.g2d.TextureRegion
import com.badlogic.gdx.graphics.g2d.freetype.FreeTypeFontGenerator
import com.badlogic.gdx.scenes.scene2d.Stage
import com.badlogic.gdx.scenes.scene2d.ui.*
import com.badlogic.gdx.scenes.scene2d.utils.ChangeListener
import com.badlogic.gdx.scenes.scene2d.utils.Drawable
import com.badlogic.gdx.scenes.scene2d.utils.TextureRegionDrawable

class Hud(
    stage: Stage,
    pause: () -> Unit,
    restart: () -> Unit,
    quit: () -> Unit
) {
    private val skin = Skin()
    private val status: Label
    private val hearts: ProgressBar
    private val dialog: Table
    private val title: Label
    private val resume: TextButton
    private val overlay: Table
    private val pauseButton: TextButton

    init {
        val packer = PixmapPacker(1024, 1024, Pixmap.Format.RGBA8888, 2, false)
        val pixmap = Pixmap(4, 4, Pixmap.Format.RGBA8888)
        pixmap.setColor(Color.WHITE)
        pixmap.fill()
        val white = packer.pack("white", pixmap)
        pixmap.dispose()

        val generator = FreeTypeFontGenerator(Gdx.files.internal("ui/Comfortaa.ttf"))
        val chars = FreeTypeFontGenerator.DEFAULT_CHARS +
            ('А'..'я').joinToString("") + "Ёё←→"
        for ((key, size) in listOf("body" to 19, "heading" to 30)) {
            val font = generator.generateFont(FreeTypeFontGenerator.FreeTypeFontParameter().apply {
                this.size = size
                characters = chars
                this.packer = packer
                minFilter = Texture.TextureFilter.Linear
                magFilter = Texture.TextureFilter.Linear
            })
            skin.add(key, font)
        }
        generator.dispose()

        check(packer.pages.size == 1) { "HUD exceeded one atlas page" }
        val texture = packer.pages.first().texture
        skin.add("hud-atlas", texture)
        val background = TextureRegionDrawable(TextureRegion(texture, white.x.toInt() + 1, white.y.toInt() + 1, 2, 2))
        packer.dispose()
        val colors = mapOf(
            "panel" to "192542ed", "shadow" to "080e228e",
            "button" to "3a507dff", "hover" to "546fa3ff", "pressed" to "2e3e60ff",
            "bar" to "4e4668ff", "fill" to "ff8a86ff"
        )
        for ((name, hex) in colors) {
            val drawable = background.tint(Color.valueOf(hex))
            if (name == "bar" || name == "fill") drawable.minHeight = 10f
            skin.add(name, drawable, Drawable::class.java)
        }
        skin.load(Gdx.files.internal("ui/skin.json"))

        val top = Table(skin).apply {
            setFillParent(true)
            top().pad(18f)
        }
        val stats = Table(skin).apply { setBackground(skin.getDrawable("panel")); pad(10f, 16f, 10f, 16f) }
        status = Label("", skin)
        hearts = ProgressBar(0f, 3f, 1f, false, skin)
        stats.add(Label("Здоровье", skin)).padRight(12f)
        stats.add(hearts).width(92f).height(10f).padRight(22f)
        stats.add(status)
        top.add(stats).left()
        top.add().expandX()
        pauseButton = button("Пауза", pause)
        top.add(pauseButton).width(115f).height(43f).right()
        stage.addActor(top)

        val bottom = Table(skin).apply { setFillParent(true); bottom().pad(16f) }
        val help = Table(skin).apply { setBackground(skin.getDrawable("panel")); pad(8f, 14f, 8f, 14f) }
        help.add(Label("A / D или ← →   Движение       Пробел   Прыжок       Esc   Пауза", skin))
        bottom.add(help)
        stage.addActor(bottom)

        overlay = Table(skin).apply {
            setFillParent(true)
            setBackground(skin.getDrawable("shadow"))
            isVisible = false
        }
        dialog = Table(skin).apply { setBackground(skin.getDrawable("panel")); pad(22f, 30f, 22f, 30f) }
        title = Label("Пауза", skin, "title")
        dialog.add(title).padBottom(18f).row()
        resume = button("Продолжить", pause)
        dialog.add(resume).width(220f).height(44f).padBottom(8f).row()
        dialog.add(button("Заново", restart)).width(220f).height(44f).padBottom(8f).row()
        dialog.add(button("Выход", quit)).width(220f).height(44f)
        overlay.add(dialog)
        stage.addActor(overlay)
    }

    private fun button(text: String, action: () -> Unit) = TextButton(text, skin).apply {
        addListener(object : ChangeListener() {
            override fun changed(event: ChangeEvent, actor: com.badlogic.gdx.scenes.scene2d.Actor) {
                action()
            }
        })
    }

    fun stats(health: Int, coins: Int) {
        hearts.value = health.toFloat()
        status.setText("Монеты: $coins / ${Level.TOTAL_COINS}")
    }

    fun show(state: GameState) {
        overlay.isVisible = state != GameState.Playing
        pauseButton.isVisible = !overlay.isVisible
        resume.isVisible = state == GameState.Paused
        title.setText(when (state) {
            GameState.Playing -> ""
            GameState.Paused -> "Пауза"
            GameState.Won -> "Все монеты собраны!"
            GameState.Lost -> "Здоровье закончилось"
        })
    }

    fun dispose() = skin.dispose()
}
