@file:JvmName("SpriteExercise")

package ru.practice.coinquest.lwjgl3

import com.badlogic.gdx.ApplicationAdapter
import com.badlogic.gdx.Gdx
import com.badlogic.gdx.Input
import com.badlogic.gdx.backends.lwjgl3.Lwjgl3Application
import com.badlogic.gdx.backends.lwjgl3.Lwjgl3ApplicationConfiguration
import com.badlogic.gdx.graphics.g2d.SpriteBatch
import com.badlogic.gdx.graphics.g2d.TextureAtlas
import com.badlogic.gdx.math.Vector2
import com.badlogic.gdx.utils.ScreenUtils
import com.badlogic.gdx.utils.viewport.FitViewport
import kotlin.math.abs

private const val SPEED = 4f

private fun advance(position: Vector2, direction: Vector2, dt: Float) {
    if (direction.len2() > 1f) direction.nor()
    position.mulAdd(direction, SPEED * dt.coerceIn(0f, 0.05f))
}

private fun measuredDistance(fps: Int, x: Float, y: Float): Float {
    val position = Vector2()
    val direction = Vector2()
    repeat(fps) { advance(position, direction.set(x, y), 1f / fps) }
    return position.len()
}

private class SpritePreview(private val verify: Boolean) : ApplicationAdapter() {
    private val viewport = FitViewport(20f, 11.25f)
    private val position = Vector2(4f, 2f)
    private val direction = Vector2()
    private lateinit var batch: SpriteBatch
    private lateinit var atlas: TextureAtlas
    private var frame = 0

    override fun create() {
        batch = SpriteBatch()
        atlas = TextureAtlas(Gdx.files.internal("images/game.atlas"))
        atlas.findRegion("player_idle_a") ?: error("Missing player region")
        if (verify) {
            for (fps in listOf(30, 144)) {
                val horizontal = measuredDistance(fps, 1f, 0f)
                val diagonal = measuredDistance(fps, 1f, 1f)
                check(abs(horizontal - SPEED) < 0.001f && abs(diagonal - horizontal) < 0.001f)
                Gdx.app.log("SpriteExercise", "${fps} FPS: horizontal=$horizontal m, diagonal=$diagonal m")
            }
            val lateFrame = Vector2()
            advance(lateFrame, direction.set(1f, 0f), 1f)
            check(lateFrame.x <= 0.201f)
            Gdx.app.log("SpriteExercise", "Long frame capped at ${lateFrame.x} m")
        }
    }

    override fun render() {
        direction.setZero()
        if (Gdx.input.isKeyPressed(Input.Keys.A) || Gdx.input.isKeyPressed(Input.Keys.LEFT)) direction.x--
        if (Gdx.input.isKeyPressed(Input.Keys.D) || Gdx.input.isKeyPressed(Input.Keys.RIGHT)) direction.x++
        if (Gdx.input.isKeyPressed(Input.Keys.W) || Gdx.input.isKeyPressed(Input.Keys.UP)) direction.y++
        if (Gdx.input.isKeyPressed(Input.Keys.S) || Gdx.input.isKeyPressed(Input.Keys.DOWN)) direction.y--
        if (verify) direction.set(1f, 1f)
        advance(position, direction, Gdx.graphics.deltaTime)
        position.x = position.x.coerceIn(0f, 19f)
        position.y = position.y.coerceIn(0f, 10.25f)
        ScreenUtils.clear(0.06f, 0.09f, 0.16f, 1f)
        viewport.apply()
        batch.projectionMatrix = viewport.camera.combined
        batch.begin()
        batch.draw(atlas.findRegion("player_idle_a"), position.x, position.y, 1f, 1f)
        batch.end()
        if (verify && frame++ == 90) Gdx.app.exit()
    }

    override fun resize(width: Int, height: Int) = viewport.update(width, height, true)
    override fun dispose() { batch.dispose(); atlas.dispose() }
}

fun main(args: Array<String>) {
    Lwjgl3Application(SpritePreview("--check" in args), Lwjgl3ApplicationConfiguration().apply {
        setTitle("CoinQuest - Sprite Exercise")
        setWindowedMode(900, 506)
        setForegroundFPS(60)
    })
}
