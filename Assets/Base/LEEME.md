# Base para el examen 🎮

Todo funciona con el **Input System nuevo** (el que trae el proyecto). No hay que cambiar Project Settings.

## ⚡ Primero (una sola vez)
1. **Window > TextMeshPro > Import TMP Essential Resources** → Import.
2. Usa el menú **Base** (barra de arriba de Unity) para armar todo con un clic.
3. Cada escena: **Ctrl+S** y luego **Base > Agregar escena actual al Build** (el Menú primero, índice 0).

## 🧰 Menú "Base" (lo más rápido)
| Opción | Qué crea |
|---|---|
| Escena completa > Plataformas 2D | Cámara 2D, piso, plataformas, monedas, enemigo, checkpoint, vacío, jugador, HUD + paneles |
| Escena completa > Top-Down 2D | Paredes, monedas, jugador top-down, HUD |
| Escena completa > Lluvia de objetos 2D | Esquivar cosas que caen, spawner que acelera, cronómetro |
| Escena completa > Tercera persona 3D | Piso, cajas, monedas, enemigo que persigue, jugador + cámara orbital |
| Escena completa > FPS 3D | Igual pero en primera persona y con disparo |
| 2D / 3D > ... | Piezas sueltas: jugador, moneda, enemigo, checkpoint, meta, disparo... |
| UI > Game Manager + HUD... | Puntos, vidas, pausa, Game Over, Victoria con botones ya conectados |
| UI > Menú principal | Jugar / Instrucciones / Créditos / Salir |
| UI > Timer, Diálogo, Barra de vida | Lo que dice |

## 📁 Scripts

### Escenas
- **SceneLoader**: `SceneLoader.Load("Nivel2")`, `.Reload()`, `.LoadNext()`, `.Quit()` con fade. Como componente sirve para botones.
- **SceneTrigger**: collider trigger que cambia de escena al entrar el Player (puertas, portales).
- **ScreenFader**: fade negro automático (no se pone en la escena).

### Movimiento
- **PlayerMovement2D**: plataformas (A/D, Espacio/W salto, doble salto, coyote time). Necesita Rigidbody2D + Collider2D.
- **TopDownMovement2D**: 8 direcciones, opción de girar hacia el mouse.
- **PlayerMovement3D**: CharacterController. Modos: relativo a cámara / tanque / ejes del mundo.
- **FirstPersonController**: FPS con mouse. La cámara es hija del Player.
- **Patrol**: va y viene entre puntos (enemigos, plataformas móviles; `carryPlayer2D`).
- **ChaseTarget**: persigue al Player si está cerca (2D/3D).
- **SimpleMotion**: rotar, flotar, moverse recto, pulsar (decorativo).
- **ParallaxLayer**: fondos con parallax o auto-scroll tipo runner.

### Cámara
- **CameraFollow**: sigue al jugador (2D/3D), con suavizado, límites y look-ahead.
- **ThirdPersonCamera**: orbita con mouse, zoom con rueda, no atraviesa paredes.
- **CameraShake**: `CameraShake.ShakeCamera(0.2f, 0.3f)`.

### Timers
- **Timer**: cuenta regresiva o cronómetro, texto, eventos, Game Over/Victoria al terminar, `AddTime()`.
- **Cooldown**: `if (cd.TryUse()) {...}`.
- **Extensiones**: `this.Delay(2f, () => ...)`, `this.Repeat(1f, () => ..., 5)`.

### Managers
- **GameManager**: `GameManager.Instance.AddScore(10)`, `LoseLife()`, `GameOver()`, `Victory()`, `Restart()`, `NextLevel()`, `GoToMenu()`. Pausa con Esc/P. Récord en PlayerPrefs. Ganar por puntos o por recoger todo.
- **AudioManager**: música que no se corta entre escenas + `AudioManager.Play(clip)`. Volumen para sliders.

### Random
- **RandomUtils**: `Chance(0.3f)`, `Pick(lista)`, `PickWeighted(items, pesos)`, `Shuffle(lista)`, `PickUnique`, `PointInBox`, `PointInCircle`, `PointOnScreen2D`, `RandomColor()`, `Dice(6)`.
- **RandomizeOnStart**: posición/rotación/escala/color/sprite/hijo aleatorio al aparecer.
- **RandomEvent**: dispara un evento cada X segundos aleatorios o con probabilidad.

### Spawners
- **Spawner**: varios prefabs con pesos; en punto/puntos/caja/círculo/borde de pantalla; intervalo aleatorio, dificultad que sube, máximo vivos, total, eventos de oleada.
- **AutoDestroy**: destruir por tiempo, fuera de pantalla o al caer.

### Gameplay
- **Health**: vida, invulnerabilidad con parpadeo, barra, puntos al morir. Jugador: pierde vida y reaparece en checkpoint.
- **DamageDealer**: daña al tocar (trigger/colisión, continuo, empuje, pisotón estilo Mario).
- **Projectile** + **Shooter**: disparar (jugador o torreta automática), apuntar al mouse, escopeta.
- **Collectible**: puntos, curar, vidas, tiempo extra, ganar.
- **Checkpoint** / **KillZone**: reaparecer / caer al vacío.
- **Interactable**: "Presiona E" (puertas, NPCs, cofres).
- **TriggerEvent**: zona comodín → UnityEvents (para todo lo demás).

### UI
- **MenuController**: paneles del menú (uno a la vez, Esc = volver).
- **UIActions**: métodos para botones (escenas, pausa, paneles, volumen, pantalla completa, links).
- **TemporaryMessage**: `TemporaryMessage.Show("¡Checkpoint!")`.
- **DialogueBox**: diálogos con máquina de escribir ("Nombre: texto").
- **ButtonHotkey**: tecla que presiona un botón.

### Utils
- **InputHelper**: `Horizontal()`, `Move()`, `JumpDown()`, `FireHeld()`, `InteractDown()`, `KeyDown(Key.R)`, `MouseWorldPosition2D()`...
- **SafeAnimator**: el Animator solo recibe parámetros que existen (Speed, Grounded, VelY, Jump, MoveX, MoveY).

## 🔑 Tips rápidos
- El jugador debe tener el tag **Player**.
- Para que el jugador dañe enemigos con DamageDealer: crea el tag **Enemy** o deja `targetTag` vacío.
- Las balas no le pegan a quien disparó (usa su tag).
- Las balas ignoran triggers sin vida (checkpoints) pero sí le pegan a enemigos con Health aunque sean trigger.
- La cámara de tercera persona NO va como hija del jugador. La de FPS SÍ.
- Botón no responde → revisa que haya **EventSystem** con **InputSystemUIInputModule** (el menú Base lo arregla solo).
