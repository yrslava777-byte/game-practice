package ru.practice.coinquest

import com.badlogic.gdx.ApplicationAdapter
import com.badlogic.gdx.Gdx
import com.badlogic.gdx.Input
import com.badlogic.gdx.InputAdapter
import com.badlogic.gdx.InputMultiplexer
import com.badlogic.gdx.graphics.OrthographicCamera
import com.badlogic.gdx.graphics.Pixmap
import com.badlogic.gdx.graphics.PixmapIO
import com.badlogic.gdx.graphics.g2d.SpriteBatch
import com.badlogic.gdx.graphics.g2d.BitmapFont
import com.badlogic.gdx.graphics.glutils.ShapeRenderer
import com.badlogic.gdx.math.MathUtils
import com.badlogic.gdx.physics.box2d.Box2D
import com.badlogic.gdx.scenes.scene2d.Stage
import com.badlogic.gdx.utils.ScreenUtils
import com.badlogic.gdx.utils.viewport.FitViewport
import kotlin.math.exp

class CoinQuest(private val checkDir: String? = null, private val demoDir: String? = null) : ApplicationAdapter() {
    private val camera = OrthographicCamera()
    private val viewport = FitViewport(20f, 11.25f, camera)
    private lateinit var batch: SpriteBatch
    private lateinit var stage: Stage
    private lateinit var hud: Hud
    private lateinit var level: Level
    private lateinit var assets: Assets
    private var jump = false
    private var previousState: GameState = GameState.Playing
    private var previousHealth = -1
    private var previousCoins = -1
    private var frame = 0
    private val demo = DemoRoute()
    private val loadingViewport = FitViewport(800f, 450f)
    private lateinit var loadingFont: BitmapFont
    private lateinit var loadingShapes: ShapeRenderer
    private var firstLoadingFrame = true

    override fun create() {
        Box2D.init()
        batch = SpriteBatch()
        assets = Assets()
        loadingFont = BitmapFont()
        loadingFont.data.setScale(2f)
        loadingShapes = ShapeRenderer()
    }

    private fun startGame() {
        assets.prepare()
        loadingFont.dispose()
        loadingShapes.dispose()
        level = Level(assets)
        stage = Stage(FitViewport(1120f, 630f), batch)
        stage.viewport.update(Gdx.graphics.width, Gdx.graphics.height, true)
        hud = Hud(stage, ::togglePause, ::restart) { Gdx.app.exit() }
        camera.position.set(10f, 5.625f, 0f)
        assets.music.isLooping = true
        assets.music.volume = 0.3f
        assets.music.play()
        Gdx.input.inputProcessor = InputMultiplexer(stage, object : InputAdapter() {
            override fun keyDown(keycode: Int): Boolean = when (keycode) {
                Input.Keys.ESCAPE -> { togglePause(); true }
                Input.Keys.SPACE -> { if (level.state == GameState.Playing) jump = true; true }
                else -> false
            }
        })
    }

    private fun togglePause() {
        level.togglePause()
        jump = false
    }

    private fun restart() {
        level.restart()
        camera.position.set(10f, 5.625f, 0f)
        jump = false
    }

    private fun renderLoading() {
        ScreenUtils.clear(0.055f, 0.07f, 0.14f, 1f)
        loadingViewport.apply()
        val projection = loadingViewport.camera.combined
        loadingShapes.projectionMatrix = projection
        loadingShapes.begin(ShapeRenderer.ShapeType.Filled)
        loadingShapes.setColor(0.18f, 0.24f, 0.36f, 1f)
        loadingShapes.rect(240f, 194f, 320f, 10f)
        loadingShapes.setColor(0.42f, 0.89f, 0.81f, 1f)
        loadingShapes.rect(240f, 194f, 320f * assets.progress, 10f)
        loadingShapes.end()
        batch.projectionMatrix = projection
        batch.begin()
        loadingFont.draw(batch, "CoinQuest", 240f, 262f)
        loadingFont.draw(batch, "Loading...", 240f, 229f)
        batch.end()
    }

    override fun render() {
        if (!::level.isInitialized) {
            if (firstLoadingFrame || !assets.update()) {
                firstLoadingFrame = false
                renderLoading()
                return
            }
            startGame()
        }
        val delta = Gdx.graphics.deltaTime
        var motion = 0f
        if (Gdx.input.isKeyPressed(Input.Keys.LEFT) || Gdx.input.isKeyPressed(Input.Keys.A)) motion--
        if (Gdx.input.isKeyPressed(Input.Keys.RIGHT) || Gdx.input.isKeyPressed(Input.Keys.D)) motion++
        if (checkDir != null) {
            motion = checkBeforeFrame()
        } else if (demoDir != null) {
            motion = demo.move(level, frame) { jump = true }
        }
        level.update(if (checkDir == null && demoDir == null) delta else Level.STEP, motion, jump)
        jump = false
        if (level.state == GameState.Playing) {
            val ease = 1f - exp(-6f * delta)
            camera.position.x = MathUtils.lerp(camera.position.x, level.x.coerceIn(10f, 30f), ease)
            camera.position.y = MathUtils.lerp(camera.position.y, (level.y + 2.5f).coerceIn(5.625f, 11f), ease)
        }
        if (previousHealth != level.health || previousCoins != level.collected) {
            hud.stats(level.health, level.collected)
            previousHealth = level.health
            previousCoins = level.collected
        }
        if (previousState != level.state) {
            hud.show(level.state)
            if (level.state == GameState.Playing) assets.music.play() else assets.music.pause()
            previousState = level.state
        }

        ScreenUtils.clear(0.055f, 0.07f, 0.14f, 1f)
        viewport.apply()
        batch.projectionMatrix = camera.combined
        batch.begin()
        batch.draw(assets.background, camera.position.x - 10f, camera.position.y - 5.625f, 20f, 11.25f)
        level.draw(batch)
        batch.end()
        stage.viewport.apply()
        stage.act(delta)
        stage.draw()
        if (checkDir != null) checkAfterFrame()
        if (demoDir != null) {
            if (frame % 3 == 0) snapshot("frame-" + (frame / 3).toString().padStart(4, '0'), demoDir)
            if (frame++ >= 1917) {
                Gdx.app.log("CoinQuest", "Demo outcome: ${level.state}, coins=${level.collected}")
                Gdx.app.exit()
            }
        }
    }

    // Render a real desktop session and verify measured state after simulating inputs and contacts.
    private fun checkBeforeFrame(): Float {
        when (frame) {
            22 -> jump = true
            85 -> togglePause()
            110 -> togglePause()
            119 -> level.placeForCheck(6.6f, 3.1f)
            133 -> level.placeForCheck(12.6f, 4.7f)
            160 -> level.placeForCheck(19.5f, 3f)
            185 -> level.placeForCheck(27.5f, 3.3f)
            210 -> level.placeForCheck(36f, 6.7f)
            255 -> restart()
            in 290..490 -> level.placeAtEnemyForCheck()
        }
        return if (frame in 23..44 || frame in 86..104) 1f else 0f
    }

    private var pauseX = 0f
    private fun checkAfterFrame() {
        when (frame) {
            37 -> check(level.y > 2.3f && level.x > 3f) { "Jump and lateral movement" }
            85 -> pauseX = level.x
            104 -> {
                check(level.state == GameState.Paused && level.x == pauseX) { "Paused movement" }
                snapshot("02-pause")
            }
            130 -> check(level.collected == 1) { "First coin collected exactly once" }
            150 -> snapshot("01-gameplay")
            220 -> {
                check(level.state == GameState.Won && level.collected == 5) { "Victory" }
                snapshot("03-victory")
            }
            270 -> check(level.health == 3 && level.collected == 0) { "Restart" }
            491 -> {
                check(level.state == GameState.Lost && level.health == 0) { "Enemy damage and defeat" }
                snapshot("04-defeat")
                Gdx.app.log("CoinQuest", "Desktop check passed. FPS=${Gdx.graphics.framesPerSecond}, world+HUD batch submissions=${batch.totalRenderCalls - lastCalls}")
                Gdx.app.exit()
            }
        }
        lastCalls = batch.totalRenderCalls
        frame++
    }

    private var lastCalls = 0

    private fun snapshot(name: String, dir: String = checkNotNull(checkDir)) {
        val screen = Pixmap.createFromFrameBuffer(0, 0, Gdx.graphics.backBufferWidth, Gdx.graphics.backBufferHeight)
        val output = Gdx.files.absolute("$dir/$name.png")
        val writer = PixmapIO.PNG().apply { setCompression(1) }
        writer.setFlipY(true)
        writer.write(output, screen)
        writer.dispose()
        screen.dispose()
    }

    override fun resize(width: Int, height: Int) {
        viewport.update(width, height)
        loadingViewport.update(width, height, true)
        if (::stage.isInitialized) stage.viewport.update(width, height, true)
    }

    override fun dispose() {
        if (::level.isInitialized) {
            level.dispose()
            stage.dispose()
            hud.dispose()
        } else {
            loadingFont.dispose()
            loadingShapes.dispose()
        }
        assets.dispose()
        batch.dispose()
    }
}
