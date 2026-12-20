package ru.practice.coinquest

import com.badlogic.gdx.graphics.g2d.SpriteBatch
import com.badlogic.gdx.graphics.g2d.TextureAtlas
import com.badlogic.gdx.math.Vector2
import com.badlogic.gdx.physics.box2d.*
import com.badlogic.gdx.utils.Pool
import kotlin.math.abs
import kotlin.math.sin

sealed interface GameState {
    data object Playing : GameState
    data object Paused : GameState
    data object Won : GameState
    data object Lost : GameState
}

class Level(private val assets: Assets) {
    companion object {
        const val WIDTH = 40f
        const val TOTAL_COINS = 5
        const val MAX_HEALTH = 3
        const val STEP = 1f / 60f
        const val PPM = 64f
    }

    private data class Platform(val x: Float, val y: Float, val w: Float, val h: Float)
    private object Floor
    private object Feet
    private object Enemy
    private class Coin {
        var body: Body? = null
        var queued = false
    }

    private val world = World(Vector2(0f, -18f), true)
    private val platforms = listOf(
        Platform(0f, 0f, WIDTH, 1f),
        Platform(5f, 2.2f, 3f, 0.35f),
        Platform(11f, 3.8f, 3.2f, 0.35f),
        Platform(18f, 2.1f, 3.5f, 0.35f),
        Platform(26f, 2.4f, 3.3f, 0.35f),
        Platform(30f, 4.1f, 3.4f, 0.35f),
        Platform(34f, 5.8f, 4f, 0.35f)
    )
    private val coinPool = object : Pool<Coin>(TOTAL_COINS) {
        override fun newObject() = Coin()
    }
    private val coins = ArrayList<Coin>(TOTAL_COINS)
    private val pending = ArrayList<Coin>(TOTAL_COINS)
    private val floorContacts = HashSet<Fixture>()
    private val spawn = Vector2(2f, 1.55f)
    private val player = body(BodyDef.BodyType.DynamicBody, spawn.x, spawn.y, 0.38f, 0.53f)
    private val enemy = body(BodyDef.BodyType.KinematicBody, 16f, 1.48f, 0.42f, 0.48f)
    private var enemyDirection = 1f
    private var facingLeft = false
    private var accumulator = 0f
    private var animTime = 0f
    private var invulnerable = 0f
    private var enemyTouching = false
    private var jumpQueued = false

    var health = MAX_HEALTH
        private set
    var collected = 0
        private set
    var state: GameState = GameState.Playing
        private set
    val x get() = player.position.x
    val y get() = player.position.y
    val onGround get() = floorContacts.isNotEmpty() && abs(player.linearVelocity.y) < 0.1f

    init {
        for (p in platforms) {
            body(BodyDef.BodyType.StaticBody, p.x + p.w / 2, p.y + p.h / 2, p.w / 2, p.h / 2)
                .fixtureList.first().userData = Floor
        }
        // Tile walls keep the player and camera inside the level.
        body(BodyDef.BodyType.StaticBody, -0.5f, 5f, 0.5f, 5f)
        body(BodyDef.BodyType.StaticBody, WIDTH + 0.5f, 5f, 0.5f, 5f)

        val feet = PolygonShape().apply { setAsBox(0.27f, 0.06f, Vector2(0f, -0.54f), 0f) }
        player.createFixture(feet, 0f).apply {
            isSensor = true
            userData = Feet
        }
        feet.dispose()
        enemy.fixtureList.first().apply { isSensor = true; userData = Enemy }

        addCoins()
        world.setContactListener(object : ContactListener {
            override fun beginContact(contact: Contact) = onContact(contact, true)
            override fun endContact(contact: Contact) = onContact(contact, false)
            override fun preSolve(contact: Contact, oldManifold: Manifold) = Unit
            override fun postSolve(contact: Contact, impulse: ContactImpulse) = Unit
        })
    }

    private fun body(type: BodyDef.BodyType, x: Float, y: Float, w: Float, h: Float): Body {
        val body = world.createBody(BodyDef().apply {
            this.type = type
            position.set(x, y)
            fixedRotation = true
        })
        val box = PolygonShape().apply { setAsBox(w, h) }
        body.createFixture(box, if (type == BodyDef.BodyType.DynamicBody) 1f else 0f).friction = 0f
        box.dispose()
        return body
    }

    private fun addCoins() {
        val positions = listOf(6.6f to 3.1f, 12.6f to 4.7f, 19.5f to 3f, 27.5f to 3.3f, 36f to 6.7f)
        for ((x, y) in positions) {
            val coin = coinPool.obtain()
            val sensor = body(BodyDef.BodyType.StaticBody, x, y, 0.22f, 0.3f)
            sensor.fixtureList.first().apply { isSensor = true; userData = coin }
            coin.body = sensor
            coin.queued = false
            coins.add(coin)
        }
    }

    private fun onContact(contact: Contact, beginning: Boolean) {
        val a = contact.fixtureA
        val b = contact.fixtureB
        val self = when {
            a.body == player -> a
            b.body == player -> b
            else -> return
        }
        val other = if (self == a) b else a
        if (self.userData === Feet) {
            if (other.userData === Floor) {
                if (beginning) floorContacts.add(other) else floorContacts.remove(other)
            }
            return
        }

        when (val item = other.userData) {
            Enemy -> enemyTouching = beginning
            is Coin -> if (beginning && !item.queued) {
                item.queued = true
                pending.add(item)
            }
        }
    }

    fun togglePause() {
        state = when (state) {
            GameState.Playing -> GameState.Paused
            GameState.Paused -> GameState.Playing
            GameState.Won, GameState.Lost -> return
        }
        jumpQueued = false
    }

    fun update(delta: Float, movement: Float, jump: Boolean) {
        if (state != GameState.Playing) return
        jumpQueued = jumpQueued || jump
        accumulator += delta.coerceIn(0f, 0.25f)
        while (accumulator >= STEP && state == GameState.Playing) {
            accumulator -= STEP
            tick(movement)
        }
    }

    private fun tick(movement: Float) {
        invulnerable = (invulnerable - STEP).coerceAtLeast(0f)
        animTime += STEP
        if (movement != 0f) facingLeft = movement < 0f
        player.setLinearVelocity(movement * 6.5f, player.linearVelocity.y)
        if (jumpQueued && floorContacts.isNotEmpty() && player.linearVelocity.y <= 0.1f) {
            player.applyLinearImpulse(0f, player.mass * 9.6f, player.position.x, player.position.y, true)
            assets.jump.play(0.5f)
        }
        jumpQueued = false

        val enemyX = enemy.position.x
        if (enemyX <= 14.5f) enemyDirection = 1f
        if (enemyX >= 17.5f) enemyDirection = -1f
        enemy.setLinearVelocity(enemyDirection * 1.8f, 0f)
        world.step(STEP, 6, 2)

        // Box2D only reports collisions inside step. Remove bodies after it finishes.
        for (coin in pending) {
            world.destroyBody(checkNotNull(coin.body))
            coins.remove(coin)
            coin.body = null
            coinPool.free(coin)
            collected++
            assets.pickup.play(0.65f)
        }
        pending.clear()

        if (enemyTouching && invulnerable == 0f) {
            health--
            invulnerable = 1.1f
            assets.hit.play(0.5f)
        }
        if (health == 0) state = GameState.Lost
        else if (collected == TOTAL_COINS) state = GameState.Won
    }

    fun draw(batch: SpriteBatch) {
        for (p in platforms) {
            var offset = 0f
            while (offset < p.w) {
                val width = minOf(1f, p.w - offset)
                batch.draw(assets.platform, p.x + offset, p.y, width, p.h)
                offset += width
            }
        }
        for (coin in coins) {
            val p = checkNotNull(coin.body).position
            val bob = sin(animTime * 5 + p.x) * 0.06f
            batch.draw(assets.coin, p.x - 0.31f, p.y - 0.31f + bob, 0.62f, 0.62f)
        }

        val enemyFrame = assets.enemy.getKeyFrame(animTime)
        drawCharacter(batch, enemyFrame, enemy.position, enemyDirection < 0f)
        val frame = when {
            floorContacts.isEmpty() && player.linearVelocity.y > 0f -> assets.jumpRise
            floorContacts.isEmpty() -> assets.jumpFall
            abs(player.linearVelocity.x) > 0.1f -> assets.run.getKeyFrame(animTime)
            else -> assets.idle.getKeyFrame(animTime)
        }
        if (invulnerable == 0f || (invulnerable * 12).toInt() % 2 == 0) {
            drawCharacter(batch, frame, player.position, facingLeft)
        }
    }

    private fun drawCharacter(batch: SpriteBatch, frame: TextureAtlas.AtlasRegion, pos: Vector2, left: Boolean) {
        val size = 76.8f / PPM
        val bottom = pos.y - 0.55f
        val start = pos.x - size / 2
        if (left) batch.draw(frame, start + size, bottom, -size, size)
        else batch.draw(frame, start, bottom, size, size)
    }

    fun restart() {
        for (coin in coins) {
            world.destroyBody(checkNotNull(coin.body))
            coin.body = null
            coinPool.free(coin)
        }
        coins.clear()
        pending.clear()
        floorContacts.clear()
        enemyTouching = false
        player.setTransform(spawn, 0f)
        player.setLinearVelocity(0f, 0f)
        enemy.setTransform(16f, 1.48f, 0f)
        enemyDirection = 1f
        facingLeft = false
        health = MAX_HEALTH
        collected = 0
        invulnerable = 0f
        animTime = 0f
        accumulator = 0f
        jumpQueued = false
        addCoins()
        state = GameState.Playing
    }

    // Controlled placement for the desktop verification, with normal collision handling.
    internal fun placeAtEnemyForCheck() = placeForCheck(enemy.position.x, 1.53f)

    internal fun placeForCheck(x: Float, y: Float) {
        player.setTransform(x, y, 0f)
        player.setLinearVelocity(0f, 0f)
    }

    fun dispose() = world.dispose()
}
