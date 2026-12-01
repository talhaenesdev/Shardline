# Shardline — Google Play release kit

Everything for the Play Console, in the order the Console asks for it. Images are in this folder.

---

## 1. Create the app (Play Console → Create app)

| Field | Value |
|---|---|
| App name | Shardline |
| Default language | English (United States) – en-US |
| App or game | Game |
| Free or paid | Free |
| Declarations | Tick the Developer Program Policies and US export laws boxes |

Package name, set by the first upload: `com.floriagames.shardline` (it can never change after that).

---

## 2. Store listing (Grow → Store presence → Main store listing)

### English (en-US)

**App name** (30 max)
```
Shardline
```

**Short description** (80 max)
```
Fly through an endless sky city and shatter glass with steel balls.
```

**Full description** (4000 max)
```
Shardline is a calm, colourful arcade game about flying forward forever and breaking glass.

You glide along a floating walkway high above a sea of clouds, through a sky city of stepped towers, arches and drifting stone. Glass hangs in the air ahead of you. Tap to throw a steel ball and watch it burst into a shower of shards.

EVERY BALL COUNTS
Each throw costs one ball; every pane you break gives one back. Aim well and the run never ends. Miss too often and you run dry.

CHAIN YOUR HITS
Break pane after pane to build your combo, then beat your best distance.

A SKY THAT NEVER STOPS CHANGING
The world shifts slowly through eight moods as you fly: Dawn, Bloom, Sunset, Dusk, Night, Aurora, Desert and Industrial, each blending into the next without a cut.

FEATURES
• Endless open-air track that builds itself as you fly
• Real-time glass shattering with electric shockwaves
• Eight colour themes that blend continuously
• Combo and best-distance tracking
• One-finger controls made for phones
• Pause any time
• Three graphics modes: Battery, Balanced and Ultra
• Plays offline. No ads. No in-app purchases.

Tap anywhere to throw. Keep the glass breaking. See how far the sky goes.
```

### Turkish (tr-TR) — add under "Manage translations"

**Short description**
```
Sonsuz bir gökyüzü şehrinde uç, çelik bilyelerle camları paramparça et.
```

**Full description**
```
Shardline, sonsuza dek ileri uçup cam kırdığın sakin ve renkli bir arcade oyunu.

Bulut denizinin üstünde, havada asılı bir yolda süzülüyorsun; çevrende kademeli kuleler, dev kemerler ve havada süzülen taşlar var. Önünde camlar asılı duruyor. Ekrana dokun, çelik bilyeyi fırlat ve camın paramparça oluşunu izle.

HER BİLYE ÖNEMLİ
Her atış bir bilyeye mal olur; kırdığın her cam bir bilye geri verir. İyi nişan alırsan koşu hiç bitmez, çok ıskalarsan bilyen tükenir.

KOMBO YAP
Camları art arda kırarak komboyu büyüt ve rekorunu geç.

HİÇ DURMADAN DEĞİŞEN BİR GÖKYÜZÜ
Yol boyunca dünya sekiz farklı havaya yavaşça geçer: Şafak, Çiçek, Gün batımı, Alacakaranlık, Gece, Kuzey ışıkları, Çöl ve Endüstriyel. Hepsi birbirine kesintisiz karışır.

ÖZELLİKLER
• Sen uçtukça kendini kuran sonsuz açık hava parkuru
• Elektrik dalgalı, gerçek zamanlı cam kırılması
• Birbirine sürekli karışan sekiz renk teması
• Kombo ve rekor mesafe takibi
• Telefon için tek parmakla oynanış
• İstediğin an duraklatma
• Üç grafik modu: Pil Tasarrufu, Dengeli ve Ultra
• İnternetsiz oynanır. Reklam yok. Uygulama içi satın alma yok.

Ekranda bir yere dokun ve fırlat. Camları kırmaya devam et. Gökyüzünün ne kadar uzağa gittiğini gör.
```

### Graphics

| Slot | File | Requirement |
|---|---|---|
| App icon | `AppIcon_512.png` | 512×512 PNG |
| Feature graphic | `FeatureGraphic_1024x500.png` | 1024×500 |
| Phone screenshots | `Screenshots/Screenshot_01..05_*.png` | 2160×1080 (2:1), 2–8 needed |

Upload the screenshots in file order; the first ones show largest.

### Store settings (Store presence → Store settings)

| Field | Value |
|---|---|
| App category | Game → Arcade |
| Tags | Arcade, Casual, Offline, Single player, Stylized |
| Contact email | your support email (required, shown publicly) |
| Website | optional (the itch.io page works) |

---

## 3. App content (Policy → App content)

| Section | Answer |
|---|---|
| Privacy policy | URL of the hosted `privacy-policy.html` (see section 5) |
| App access | All functionality is available without special access |
| Ads | No, my app does not contain ads |
| Content rating | Fill the IARC questionnaire: category **Game**; answer **No** to violence (abstract glass breaking only, no characters), fear, sexuality, language, controlled substances, gambling, user interaction, sharing location, digital purchases. Expected result: Everyone / PEGI 3 |
| Target audience | 13 and over is the simplest (13–15, 16–17, 18+). Including under-13 puts the app under the Families policy and its extra requirements |
| News app | No |
| COVID-19 app | No (if asked) |
| Data safety | **No data collected, no data shared.** Questions: "Does your app collect or share any of the required user data types?" → No. Saved best distance and settings stay on the device, which Google does not count as collection |
| Government app | No |
| Financial features | My app doesn't provide any financial features |
| Health | No health features |

Before answering Data safety, the Unity Analytics and Cloud Diagnostics services in this project are switched off (ProjectSettings/UnityConnectSettings); keep them off or update the answers.

---

## 4. Release (Test and release → Production → Create new release)

1. Play App Signing: accept "Use Google-generated key". Your `shardline.keystore` (alias `shardline`) stays the **upload key**.
2. Upload `Builds/Android/Shardline-1.0.0.aab`.
3. Release name: `1.0.0 (1)`.
4. Release notes:
```
<en-US>
First release of Shardline: fly the endless sky city and shatter glass.
</en-US>
<tr-TR>
Shardline'ın ilk sürümü: sonsuz gökyüzü şehrinde uç ve camları kır.
</tr-TR>
```
5. Countries: choose where to publish (all countries is fine).
6. Review release → Start rollout to Production. The first review usually takes a few days.

Every later upload needs a higher **version code** (Player Settings → Other → Bundle Version Code: 2, 3, …).

---

## 5. Hosting the privacy policy

Play needs a public URL. Any of these works:
- **GitHub Pages:** a public repository with `privacy-policy.html` renamed to `index.html`, Pages switched on.
- **Google Sites:** paste the text into a free site.
- **itch.io:** a separate page or a section of the Shardline page.

Fill in `[DATE]` and `[CONTACT EMAIL]` in the file first.
