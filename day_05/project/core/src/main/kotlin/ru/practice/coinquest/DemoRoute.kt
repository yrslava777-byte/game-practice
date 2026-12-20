package ru.practice.coinquest

import kotlin.math.abs

/** Reproducible walkthrough for the video, using the same movement and jumping as the keyboard. */
internal class DemoRoute {
    private data class Leg(val x: Float, val jump: Boolean = false, val wait: Int = 0)
    private val route = listOf(
        Leg(3.2f, wait = 45), Leg(6.6f, jump = true, wait = 105),
        Leg(7.1f), Leg(12.6f, jump = true, wait = 110),
        Leg(13.65f), Leg(19.5f, jump = true, wait = 100),
        Leg(23.9f), Leg(27.5f, jump = true, wait = 100),
        Leg(28f), Leg(31.7f, jump = true, wait = 70),
        Leg(32f), Leg(36f, jump = true, wait = 85)
    )
    private var index = 0
    private var reached = -1
    private var launched = false

    fun move(level: Level, frame: Int, jump: () -> Unit): Float {
        if (frame < 180 || index == route.size || level.state != GameState.Playing) return 0f
        val leg = route[index]
        if (leg.jump && !launched) {
            if (!level.onGround) return 0f
            jump()
            launched = true
        }
        val difference = leg.x - level.x
        if (abs(difference) > 0.055f && reached < 0) return (difference * 8f).coerceIn(-1f, 1f)
        if (!level.onGround) return 0f
        if (reached == -1) reached = frame
        if (frame - reached >= leg.wait) {
            index++
            reached = -1
            launched = false
        }
        return 0f
    }
}
