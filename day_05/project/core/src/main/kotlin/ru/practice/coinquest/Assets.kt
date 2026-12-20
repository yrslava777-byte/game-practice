package ru.practice.coinquest

import com.badlogic.gdx.assets.AssetManager
import com.badlogic.gdx.audio.Music
import com.badlogic.gdx.audio.Sound
import com.badlogic.gdx.graphics.g2d.Animation
import com.badlogic.gdx.graphics.g2d.TextureAtlas
import com.badlogic.gdx.utils.Array

class Assets {
    private val manager = AssetManager()

    init {
        manager.load("images/game.atlas", TextureAtlas::class.java)
        manager.load("audio/jump.wav", Sound::class.java)
        manager.load("audio/coin.wav", Sound::class.java)
        manager.load("audio/hit.wav", Sound::class.java)
        manager.load("audio/music.wav", Music::class.java)
    }

    fun update() = manager.update()
    val progress get() = manager.progress

    private val atlas: TextureAtlas by lazy { manager.get("images/game.atlas") }
    private fun region(name: String): TextureAtlas.AtlasRegion =
        checkNotNull(atlas.findRegion(name)) { "Missing atlas region: $name" }

    private fun animation(frameTime: Float, vararg names: String) =
        Animation(frameTime, Array(names.map(::region).toTypedArray()), Animation.PlayMode.LOOP)

    val coin by lazy { region("coin") }
    val platform by lazy { region("platform") }
    val background by lazy { region("background") }
    val jumpRise by lazy { region("player_jump_rise") }
    val jumpFall by lazy { region("player_jump_fall") }
    val idle by lazy { animation(0.35f, "player_idle_a", "player_idle_b") }
    val run by lazy { animation(0.10f, "player_run_a", "player_run_b") }
    val enemy by lazy { animation(0.20f, "enemy_a", "enemy_b") }
    val jump: Sound by lazy { manager.get("audio/jump.wav") }
    val pickup: Sound by lazy { manager.get("audio/coin.wav") }
    val hit: Sound by lazy { manager.get("audio/hit.wav") }
    val music: Music by lazy { manager.get("audio/music.wav") }

    fun prepare() {
        // Resolve atlas frames once before entering the game loop.
        listOf(coin, platform, background, jumpRise, jumpFall, idle, run, enemy, jump, pickup, hit, music)
    }

    fun dispose() = manager.dispose()
}
