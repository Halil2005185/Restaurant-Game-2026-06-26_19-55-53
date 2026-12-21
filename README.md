# 🥙 Restaurant Game: Shawarma Shop Simulator

A 2D time-management cooking game built with **Unity 6** and **C#**. You run a shawarma counter: customers walk in, each one shows an order, and you build the wrap, add the sauce, hand over the drink and serve them before they run out of patience.

<p align="center">
  <img src="Assets/Sprites/Kitchen.png" alt="Kitchen counter" width="720">
</p>

---

## 📌 Overview

| | |
|---|---|
| **Genre** | 2D casual / time management / cooking simulation |
| **Engine** | Unity 6 (`6000.5.1f1`) |
| **Language** | C# |
| **Render pipeline** | Universal Render Pipeline (URP) with the 2D Renderer |
| **Platforms** | Windows, macOS (build profiles included) |
| **Team** | 2 developers |
| **Status** | Playable prototype, in active development |

---

## 🎮 Game Concept

The player works behind the counter of a shawarma (döner) shop. Each round lasts **3 minutes**. In that time you serve as many customers as you can, correctly, to earn money and points.

### Gameplay loop
1. **A customer arrives.** New customers spawn every few seconds and walk to the counter or wait in the queue (up to 2 at a time).
2. **Read the order.** Click the customer and a speech bubble shows the order with icons: the shawarma's ingredients, the sauce and any drink.
3. **Prepare the food.** Click the bread, then click ingredients from the counter trays to add them to the wrap.
4. **Add the sauce.** Pick the right sauce, or none if the order has none.
5. **Serve.** Click the customer to deliver the shawarma, and select and give them a drink if they asked for one.
6. **Get paid or lose money.**
   - ✅ Correct order: **+15 money** and **+10 score**
   - ❌ Wrong order: **−5 money**
7. **Watch the clock.** Each customer waits **60 seconds**, then leaves unserved. When the 3-minute round ends, the **Game Over** screen shows the results, with options to restart or return to the main menu.

### Menu content
| Category | Items |
|---|---|
| **Food** | Shawarma (döner wrap) |
| **Ingredients** | Meat, Fries, Pickles, Parsley, Onion, Tomato, Lettuce |
| **Sauces** | Garlic, Hot, Mustard, BBQ, Ketchup (or none) |
| **Drinks** | Cola, Fanta, Sprite, Water, Ayran |

Orders are **randomly generated**: 0–3 unique ingredients, a random sauce and an optional drink. No two customers are guaranteed the same order.

---

## 🖼️ Screenshots & Art

<p align="center">
  <img src="Assets/Sprites/ShawermaMachean-removebg-preview.png" alt="Shawarma machine" height="180">
  &nbsp;
  <img src="Assets/Sprites/old%20man.png" alt="Customer" height="180">
  &nbsp;
  <img src="Assets/Sprites/blond%20girl.png" alt="Customer" height="180">
  &nbsp;
  <img src="Assets/Sprites/blond%20man.png" alt="Customer" height="180">
</p>

<p align="center">
  <img src="Assets/Sprites/garlic.png" alt="Garlic sauce" height="70">
  <img src="Assets/Sprites/hot.png" alt="Hot sauce" height="70">
  <img src="Assets/Sprites/hardal.png" alt="Mustard" height="70">
  <img src="Assets/Sprites/ayran.png" alt="Ayran" height="70">
  <img src="Assets/Sprites/fanta.png" alt="Fanta" height="70">
  <img src="Assets/Sprites/sprite.png" alt="Sprite" height="70">
  <img src="Assets/Sprites/parsley-2.png" alt="Parsley" height="70">
  <img src="Assets/Sprites/pickls.png" alt="Pickles" height="70">
</p>

<!-- Gameplay screenshots: save them in docs/screenshots/ and add them here, e.g.
<img src="docs/screenshots/main-menu.png" width="400"> <img src="docs/screenshots/gameplay.png" width="400">
-->

---

## 🛠️ Tech Stack

### Engine & language
- **Unity 6** (`6000.5.1f1`)
- **C#** (.NET / Mono scripting backend)
- **Universal Render Pipeline (URP)** with the **2D Renderer** and 2D lighting (`Renderer2D.asset`, `Lit2DSceneTemplate`)

### Unity packages and libraries
| Package | Used for |
|---|---|
| `com.unity.render-pipelines.universal` | URP 2D rendering |
| `com.unity.2d.sprite` / `2d.animation` | Sprites and customer animation |
| `com.unity.2d.tilemap` (+ extras) | Tile-based environment |
| `com.unity.2d.spriteshape` | 2D shapes |
| `com.unity.2d.aseprite` / `2d.psdimporter` | Importing Aseprite and Photoshop art |
| `com.unity.ugui` (incl. TextMeshPro) | UI: menus, timer, money/score, order bubbles |
| `com.unity.inputsystem` | New Input System (`InputSystem_Actions`) |
| `com.unity.timeline` | Sequencing and cutscene support |
| `com.unity.test-framework` | Unit and play-mode testing |
| `com.unity.services.cloud-build` | Cloud build integration |
| Unity Audio module | Background music, SFX and UI sounds |

### Tools
- **Unity Editor 6**: scenes, prefabs, build profiles
- **Visual Studio Code / Visual Studio / JetBrains Rider**: C# development
- **Git & GitHub**: version control, branching and pull requests
- **remove.bg**: background removal for sprite art
- **Aseprite / Photoshop pipeline**: supported through the Unity importers

---

## 🧱 Architecture

The code is organised by feature under `Assets/Scripts/`:

```
Assets/Scripts/
├── Managers/      GameManager (round timer and state), MoneyManager (money and score),
│                  CustomerManager (spawning and queue), OrderManager
├── Customer/      Customer (order logic and validation), CustomerMovement,
│                  CustomerTimer (patience), CustomerAnimation
├── Orders/        Order, OrderItem, OrderGenerator (random order creation)
├── Food/          FoodController (current wrap), ingredient and sauce spawners
├── Drinks/        DrinkManager, DrinkButton
├── Sandwich/      SandwichManager, SandwichButton
├── Data/          Enums: Food, Ingredient, Sauce, Drink
├── UI/            OrderBubbleUI, MoneyUI, TimerUI, GameOverUI, IngredientIconDatabase
├── Editor/        GameSetupEditor (editor tooling)
└── AudioManager, MusicManager, ButtonSound, MainMenuManager
```

**Design patterns and techniques**
- **Singleton managers** (`GameManager`, `MoneyManager`, `FoodController`, `DrinkManager`, `SandwichManager`) for global game state.
- **Enum-based data model** for ingredients, sauces, drinks and food, which keeps orders easy to compare.
- **Static factory** (`OrderGenerator`) for random orders without repeated ingredients.
- **Order validation**: the prepared ingredients and sauce are compared with the customer's order.
- **Queue system**: the counter spot and a waiting spot, freed when a customer leaves.
- **Prefab-based customers** with randomised sprites.
- **Data-driven UI**: an icon database maps each ingredient, sauce or drink to its sprite for the order bubble.
- **Mouse interaction** via `OnMouseDown` on 2D colliders.

### Scenes
| Scene | Purpose |
|---|---|
| `StartMinue` | Main menu: Start, Settings, Exit |
| `GameScene` | Main gameplay |
| `mainGameTest` | Testing sandbox |

---

## 🔊 Audio
- **Background music**: "Restaurant" by Retrositive (royalty-free)
- **Sound effects**: bread, success and sauce sounds
- **UI**: click and toggle sounds (Mixkit), with a mute toggle in `AudioManager`

---

## 🚀 Getting Started

### Requirements
- **Unity Hub** with **Unity 6 (`6000.5.1f1`)** installed
- Windows or macOS

### Run the project
```bash
git clone https://github.com/Halil2005185/Restaurant-Game-2026-06-26_19-55-53.git
```
1. Open **Unity Hub**, click **Add → Add project from disk** and select the cloned folder.
2. Open it with Unity `6000.5.1f1`. The first import takes a few minutes.
3. Open `Assets/Scenes/StartMinue.unity` and press **▶ Play**.

### Build
`File → Build Profiles` → choose **Windows** or **macOS** → **Build**.

---

## 🗺️ Roadmap
- [ ] More dishes (chicken shawarma, plates, sandwiches)
- [ ] Levels with increasing difficulty
- [ ] Customer mood and tips based on speed
- [ ] Upgrades shop using earned money
- [ ] Saved high scores
- [ ] Mobile (touch) support

---

## 👥 Team
| Name | Role |
|---|---|
| **Halil Ismail** ([@Halil2005185](https://github.com/Halil2005185)) | Game developer: gameplay systems, managers, UI |
| **Anas Brmjne** | Game developer: gameplay features |

---

## 📝 نبذة بالعربي

**لعبة مطعم شاورما** ثنائية الأبعاد مبنية بمحرك **Unity 6** ولغة **C#**. يلعب اللاعب دور البائع: الزبائن يدخلون، وكل زبون يطلب شاورما بمكوّنات وصوص ومشروب معيّنة، واللاعب يحضّر الطلب ويسلّمه قبل أن ينفد صبر الزبون (60 ثانية). مدة الجولة 3 دقائق. الطلب الصحيح يعطي **+15 مال و+10 نقاط**، والطلب الخاطئ يخصم **5**.

**التقنيات:** Unity 6، C#، URP 2D، Input System، uGUI/TextMeshPro، 2D Animation، Tilemap، Git وGitHub.
