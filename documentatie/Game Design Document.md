# Game Design Document: Dig to the centre!

Keuzedeel K0788 Basis programmeren van games
Software Developer leerjaar 2

---

## 1. Gameconcept

**Genre**
2D incremental mining game in pixel art stijl.

**Doel**
je bent een poppetje in een 2D wereld en je doel is om zo diep mogelijk naar het midden van de aarde te graven. je loopt bovengronds naar een verticale shaft en daar ga je ore minen tot je backpack vol is en dan ga je terug naar boven om te verkopen en upgrades te kopen zodat je weer dieper kan komen.

**Uitdaging**
hoe dieper je gaat hoe harder de steen en hoe zeldzamer en meer waard de ore. je kan de diepere lagen pas minen als je pickaxe sterk genoeg is en je backpack is in het begin klein dus je moet slim kiezen welke upgrades je eerst koopt. ook wordt het steeds donkerder hoe dieper je gaat.

**Doelgroep**
voor mensen die houden van een rustig en leuk incremental spelletje dat je ook een beetje in de achtergrond kan spelen.

**Wensen en afspraken**
- de game moet een werkend MVP hebben: het eerste level van de mine met een werkende backpack, een parallax achtergrond en minimaal 10 werkende upgrades.
- de mine moet elke keer random gegenereerd worden.
- minimaal 2 klasgenoten testen de game en geven feedback.
- alles wordt bijgehouden in GitHub zodat ik niet weer mijn werk kwijt raak.

---

## 2. Gameplay en spelmechanieken

**Besturing**
| Toets | Actie |
|---|---|
| A / D | naar links en rechts lopen |
| Spatie | springen (alleen als je op de grond staat) en met de jetpack upgrade vasthouden om te vliegen |
| Linkermuisknop vasthouden | het blok naast je minen in de richting van je muis (boven onder links of rechts) |
| E | verkopen als je bij de sell stand staat |
| T | teleporteren naar de oppervlakte (als je de Teleporter upgrade hebt) |
| Upgrades knop (rechtsonder) | upgrade scherm openen en sluiten |
| End Day knop (rechtsonder) | dag afsluiten |

**Minen**
je houdt de linkermuisknop vast en het blok wordt steeds donkerder tot hij kapot gaat. elk blok heeft health en een hardness en als je pickaxe level lager is dan de hardness krijg je de melding "Pickaxe too weak!". zit er ore in het blok dan gaat die in je backpack.

**De mine**
de mine is een shaft van 8 blokken breed en 100 blokken diep die elke keer random wordt gemaakt. er zijn 4 lagen steen van 25 rijen en elke laag is harder dan de vorige.

| Ore | Waarde | Vanaf rij | Kans per blok |
|---|---|---|---|
| Coal | $5 | 0 | 12% |
| Copper | $10 | 5 | 8% |
| Iron | $15 | 20 | 7% |
| Silver | $25 | 35 | 5% |
| Gold | $40 | 50 | 4% |
| Ruby | $100 | 75 | 2% |

**Backpack en verkopen**
je backpack kan in het begin 10 ore dragen. als hij vol is kan je geen ore meer minen en moet je terug naar boven. bij de sell stand komt bovenaan "Press E to sell" en als je op E drukt wordt je backpack verkocht en krijg je geld.

**Upgrades**
via de Upgrades knop rechtsonder open je het upgrade scherm. elke upgrade heeft levels en wordt elk level duurder.

| # | Upgrade | Wat doet het | Startprijs | Max level |
|---|---|---|---|---|
| 1 | Bigger Backpack | +5 plek in je backpack | $50 | 5 |
| 2 | Faster Mining | 30% sneller minen | $40 | 5 |
| 3 | Stronger Pickaxe | hardere steen kunnen breken | $150 | 3 |
| 4 | Faster Walking | sneller lopen | $30 | 4 |
| 5 | Higher Jump | hoger springen | $30 | 3 |
| 6 | Better Prices | ore verkoopt voor 20% meer | $75 | 5 |
| 7 | Lucky Strike | +10% kans op dubbele ore | $100 | 4 |
| 8 | Jetpack | spatie vasthouden om omhoog te vliegen | $250 | 3 |
| 9 | Brighter Lamp | verder kunnen kijken in het donker | $60 | 4 |
| 10 | Teleporter | met T terug naar de oppervlakte | $300 | 1 |

**Dagen**
met de End Day knop sluit je een dag af. je backpack wordt automatisch verkocht en je ziet hoeveel profit je die dag hebt gemaakt en daarna ga je terug naar de oppervlakte en wordt er een nieuwe mine gemaakt.

**Winnen en verliezen**
er is niet echt een win en verlies systeem omdat het een incremental game is. het doel is om steeds dieper te komen en meer geld te verdienen. je kan niet dood gaan het ergste wat kan gebeuren is dat je backpack vol zit of je pickaxe te zwak is.

---

## 3. Vormgeving en assets

**Visuele stijl**
pixel art van 16x16 pixels per blok met een rustige en cozy sfeer. bovengronds is het licht met gras en een lucht en hoe dieper je gaat hoe donkerder het wordt zodat je je lamp nodig hebt.

**Assets**
| Asset | Status | Gemaakt door |
|---|---|---|
| Grass block | klaar | zelf gemaakt in Piskel |
| Ground (dirt) block | klaar | zelf gemaakt in Piskel |
| Stone block 1 t/m 4 | klaar | zelf gemaakt in Piskel |
| Ore blokken | tijdelijk: steen met de kleur van de ore | eigen sprites komen nog |
| Sell stand | tijdelijk: gekleurd blok met tekst SELL | placeholder |
| Speler | tijdelijk: witte cirkel | placeholder |
| Parallax achtergrond (lucht bergen heuvels bomen) | bezig | zelf maken in Piskel |
| UI (HUD upgrade scherm knoppen) | klaar | Unity UI met TextMeshPro |

**Audio (nog niet gedaan)**
een paar leuke sound effects tijdens het minen een UI sound voor het klikken op knoppen en background music in game.

**Bronnen**
alle sprites maak ik zelf in Piskel. het lettertype is de standaard font van TextMeshPro die bij Unity zit. als ik later externe assets of geluiden gebruik zet ik de bron en licentie hier.

---

## 4. Technische keuzes

**Game engine: Unity 6 (6000.4.1f1)**
unity is een grote en oude engine wat betekent dat ik meer tutorials en dingen erover op kan zoeken. unity heeft ook alles wat ik nodig heb voor deze game zoals Tilemaps voor de blokken en 2D lights voor het donker worden in de mine.

**Programmeertaal: C#**
unity gebruikt C# waar ik persoonlijk ook meer in geïnteresseerd ben en wat ik ook in de rest van mijn opleiding kan gebruiken.

**Alternatief: Godot met GDScript**
godot is ook goed voor 2D maar godot gebruikt zijn eigen taal GDScript en die kan ik verder nergens voor gebruiken. ook zijn er minder tutorials voor de dingen die ik wil maken.

**Ontwikkelomgeving**
- Unity editor met het URP 2D template
- VS Code voor de scripts
- het nieuwe Input System voor de besturing
- Piskel voor de pixel art
- GitHub met Git LFS voor versiebeheer (de sprites gaan via LFS)

---

## 4b. Technisch ontwerp

hoe de spelregels in Unity en code zijn opgelost.

| Onderdeel | Oplossing |
|---|---|
| Speler bewegen | `PlayerMovementScript` met een Rigidbody2D. in FixedUpdate wordt de snelheid gezet. springen kan alleen als `IsGrounded()` een contactpunt vindt waarvan de normal naar boven wijst zodat je niet tegen muren of in de lucht kan springen. |
| Camera | `CameraFollowScript` zet de camera in LateUpdate op de positie van de speler. |
| Mine maken | `MineGenerator` vult een Tilemap met 2 loops (rijen en kolommen). per blok wordt een `MineCell` gemaakt met health hardness en ore en die wordt opgeslagen in een Dictionary met de positie als key. `PickOre` kiest met `Random.value` welke ore er in komt dus elke run is anders. muren en bodem worden er automatisch bij gezet. |
| Ore data | `OreType` is een Serializable class met naam waarde kleur minDepth en kans zodat ik alles in de Inspector kan aanpassen. |
| Minen | `PlayerMining` kijkt waar je muis is ten opzichte van de speler en kiest daarmee de richting. met `WorldToCell` wordt het blok gevonden en met `GetCell` de data. health gaat omlaag met `mineSpeed * Time.deltaTime` en het blok wordt donkerder met `Mathf.Lerp`. bij 0 wordt `RemoveCell` aangeroepen. klikken op een knop mined niet door `IsPointerOverGameObject`. |
| Backpack | `Backpack` houdt Count en Value bij. `IsFull` checkt of hij vol is en `Empty()` geeft het geld terug keer de prijs multiplier. |
| Geld | `Wallet` met `Add` en `Spend`. `Spend` geeft false terug als je te weinig geld hebt. |
| Verkopen | `SellZone` op een trigger collider. bij OnTriggerEnter2D komt de prompt en bij E wordt er verkocht. |
| HUD | `HUD` is een singleton zodat elk script `HUD.ShowMessage()` kan aanroepen. hij laat dag geld backpack en diepte zien. |
| Upgrades | `Upgrade` (data + prijs formule `baseCost * costMultiplier ^ level`) en `UpgradeManager` die bij kopen alle stats opnieuw uitrekent vanaf de startwaardes met `ApplyAll()`. |
| Upgrade scherm | `ShopUI` maakt voor elke upgrade een knop van een template en `Toggle()` opent en sluit het scherm. |
| Jetpack teleport lamp | `PlayerAbilities`. de Global Light 2D wordt met `Mathf.Lerp` donkerder hoe dieper je bent en de speler heeft een Light2D lamp waarvan de radius groter wordt met de lamp upgrade. |
| Dagen | `DayManager` verkoopt de backpack rekent de profit uit roept `Generate()` aan voor een nieuwe mine en zet de speler terug. |
| Parallax | `ParallaxLayer` beweegt elke achtergrond laag een stukje mee met de camera (speedX en speedY) zodat het diepte geeft. |

---

## 5. Functionaliteiten en prioriteiten (MoSCoW)

**Must have**
- beweging en springen ✅
- random mine met lagen en ore ✅
- minen ✅
- backpack en verkopen ✅
- minimaal 10 upgrades ✅
- parallax achtergrond (bezig)

**Should have**
- eigen sprites voor de ore en de speler
- geluid bij minen en UI en achtergrond muziek
- End Day systeem ✅
- hoofdmenu

**Could have**
- mensen die voor je werken (workers)
- artifacts en een story
- opslaan van je voortgang
- een mine die dieper gaat dan 100 rijen

**Won't have**
- multiplayer
- enemies (staat in mijn eerste idee maar past niet bij een rustige game)

---

## 6. Planning en afstemming

| Week | Wat | Status |
|---|---|---|
| Week 1 | C# en Unity leren, project aanmaken en op GitHub zetten (25-11) | klaar |
| Week 2 | movement en camera scripts (01-12 en 04-12) | klaar |
| Week 3 | pixel art voor de blokken, mine generator, minen, backpack en verkopen (11-12) | klaar |
| Week 3 | 10 upgrades, upgrade scherm, End Day, lamp en donker worden (11-12) | klaar |
| Week 4 | parallax achtergrond, sprites voor ore en speler | bezig |
| Week 5 | geluid, testen met 2 klasgenoten, bugs fixen | nog doen |
| Week 6 | documentatie afmaken, demonstreren en evalueren | nog doen |

**Wat er veranderd is en waarom**
- ik was eerst bezig met een ander project (Grappling man) maar ik ben gewisseld naar Dig to the centre. ook was ik een keer per ongeluk alles kwijt en moest ik opnieuw beginnen. daarom staat nu alles in GitHub.
- het project stond eerst in een hele diepe map en dat gaf errors omdat het pad te lang was (meer dan 260 tekens). ik heb het project verplaatst naar `C:\Unity\Dig to the centre`.
- minen ging eerst met WASD maar dat werd linkermuisknop vasthouden omdat je dan beter kan kiezen welk blok je mined en WASD alleen voor lopen is.
- verkopen ging eerst automatisch als je de sell stand aanraakte. nu moet je op E drukken zodat je niet per ongeluk verkoopt.
- de shop was eerst een stand waar je naartoe moest lopen maar het werd een Upgrades knop rechtsonder omdat dat sneller is.
- de End Day knop is erbij gekomen zodat de mine weer vol wordt en je per dag kan zien hoeveel profit je maakt.

---

## 7. Testplan

| # | Test | Verwacht |
|---|---|---|
| 1 | spatie drukken in de lucht of tegen een muur | er gebeurt niks je springt niet |
| 2 | linkermuisknop vasthouden op een blok onder je | blok wordt donkerder en gaat kapot en je valt naar beneden |
| 3 | blok minen in een laag die te hard is | blok gaat niet kapot melding "Pickaxe too weak!" |
| 4 | ore minen met een volle backpack | blok gaat niet kapot melding "Backpack full!" en je verliest geen ore |
| 5 | bij de sell stand op E drukken met ore | backpack leeg geld omhoog melding "Sold for $..." |
| 6 | upgrade kopen zonder genoeg geld | melding "Not enough money" en er verandert niks |
| 7 | upgrade kopen met genoeg geld | geld gaat omlaag level omhoog prijs omhoog en de stat verandert |
| 8 | upgrade op max level | knop laat MAX zien en kan niet meer geklikt worden |
| 9 | End Day klikken | backpack verkocht profit melding nieuwe mine speler terug boven dag +1 |
| 10 | klikken op een knop terwijl je naast een blok staat | er wordt niet gemined |
| 11 | twee keer Play drukken | de mine ziet er elke keer anders uit |

---

## 8. Testrapport

**Eigen tests tijdens het bouwen**

| Test | Verwacht | Werkelijk | Actie / hertest |
|---|---|---|---|
| tiles naast elkaar zetten | blokken sluiten aan | er zaten gaten tussen de blokken omdat de sprite 32x32 was met een lege rand en het blok zelf maar 16x16 | in de Sprite Editor de rect op X 8 Y 3 W 16 H 16 gezet en PPU 16. hertest OK |
| tiles na de rect aanpassing | blokken zichtbaar | blokken waren onzichtbaar (vierkantjes met een streep) | Reimport en Refresh All Tiles. hertest OK |
| spatie in de lucht | niet springen | je kon oneindig springen want de `allowJumping` variabele werd nooit gecheckt | `IsGrounded()` met contactpunten gemaakt. hertest OK |
| minen | blok gaat kapot | het werkte wel maar je zag niks gebeuren tot het blok weg was dus het leek kapot | blok wordt nu donkerder tijdens het minen. hertest OK: blok kapot na ongeveer 0.7 seconde |
| SELL tekst lezen | tekst leesbaar | witte tekst op een witte lucht was niet te lezen | tekst donkerbruin en bold gemaakt. hertest OK |
| verkopen 2 ore | geld omhoog | $45 en melding "Sold for $45" | geen actie nodig |
| upgrade kopen met $0 | "Not enough money" | "Not enough money" | geen actie nodig |
| Bigger Backpack kopen | capacity 15 prijs $90 | capacity 15 prijs $90 | geen actie nodig |
| Teleporter kopen | MAX en knop uit | MAX en knop uit | geen actie nodig |
| S toets na de muis wissel | niet meer minen | niet minen | geen actie nodig |
| End Day | nieuwe mine en dag 2 | 800 blokken terug speler terug boven $40 "Day 1 done! Profit: $40" dag 2 | geen actie nodig |

**Tests door klasgenoten (nog doen)**

| Tester | Wat getest | Feedback | Wat ik heb aangepast |
|---|---|---|---|
| klasgenoot 1 | | | |
| klasgenoot 2 | | | |

vragen voor de testers:
- hoe voelt het minen?
- werkt de backpack goed en is het duidelijk wanneer hij vol is?
- hoe voelen de upgrades en zijn de prijzen eerlijk?
- is alles duidelijk zonder uitleg?
