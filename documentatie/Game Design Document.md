# game design document: dig to the centre!

keuzedeel k0788 basis programmeren van games
software developer leerjaar 2

---

## 1. gameconcept

**genre**
2d mining game in pixel art waar je steeds verder komt door upgrades (incremental).

**doel**
je bent een poppetje en je moet zo diep mogelijk graven naar het midden van de aarde. je mined ore tot je backpack vol is en dan ga je naar boven om te verkopen en upgrades te kopen zodat je dieper kan.

**uitdaging**
hoe dieper je gaat hoe harder de steen en hoe meer de ore waard is. voor diepere lagen heb je een betere pickaxe nodig en het wordt ook steeds donkerder.

**doelgroep**
mensen die houden van een rustig spelletje dat je ook een beetje in de achtergrond kan spelen.

**afspraken**
- mvp: het eerste level van de mine met een werkende backpack een parallax achtergrond en minimaal 10 upgrades
- de mine is elke keer anders
- 2 klasgenoten testen de game
- alles staat op github zodat ik niks meer kwijt raak

---

## 2. gameplay

**besturing**
| toets | wat het doet |
|---|---|
| a / d | lopen |
| spatie | springen (en vliegen met de jetpack) |
| linkermuisknop vasthouden | minen in de richting van je muis |
| e | verkopen bij de sell stand |
| t | terug naar boven (met de teleporter upgrade) |
| upgrades knop rechtsonder | upgrade scherm open en dicht |
| end day knop rechtsonder | dag afsluiten |

**minen**
je houdt de linkermuisknop vast en het blok wordt donkerder tot hij kapot gaat. zit er ore in dan gaat die in je backpack. is je pickaxe te zwak dan krijg je "pickaxe too weak!".

**de mine**
de mine is 8 blokken breed en 100 blokken diep en wordt elke keer random gemaakt. er zijn 4 lagen steen en elke laag is harder.

| ore | waarde | vanaf rij | kans |
|---|---|---|---|
| coal | $5 | 0 | 12% |
| copper | $10 | 5 | 8% |
| iron | $15 | 20 | 7% |
| silver | $25 | 35 | 5% |
| gold | $40 | 50 | 4% |
| ruby | $100 | 75 | 2% |

**backpack en verkopen**
je backpack kan eerst 10 ore dragen. is hij vol dan moet je naar boven. bij de sell stand staat bovenaan "press e to sell" en dan krijg je geld.

**upgrades**
| upgrade | wat het doet | prijs | max level |
|---|---|---|---|
| bigger backpack | +5 plek | $50 | 5 |
| faster mining | 30% sneller minen | $40 | 5 |
| stronger pickaxe | hardere steen breken | $150 | 3 |
| faster walking | sneller lopen | $30 | 4 |
| higher jump | hoger springen | $30 | 3 |
| better prices | ore 20% meer waard | $75 | 5 |
| lucky strike | 10% kans op dubbele ore | $100 | 4 |
| jetpack | spatie vasthouden om te vliegen | $250 | 3 |
| brighter lamp | verder kijken in het donker | $60 | 4 |
| teleporter | met t terug naar boven | $300 | 1 |

elk level wordt de upgrade duurder.

**dagen**
met end day wordt je backpack verkocht en zie je je profit van die dag. daarna ga je terug naar boven en komt er een nieuwe mine.

**winnen en verliezen**
er is geen echte win of verlies want het is een incremental game. je doel is gewoon steeds dieper komen en meer geld verdienen.

---

## 3. vormgeving en assets

**stijl**
pixel art van 16x16 per blok. boven is het licht en hoe dieper hoe donkerder.

| asset | status | gemaakt door |
|---|---|---|
| grass block | klaar | zelf in piskel |
| dirt block | klaar | zelf in piskel |
| 4 stone blocks | klaar | zelf in piskel |
| ore | tijdelijk steen met een kleur | eigen sprites komen nog |
| sell stand | tijdelijk een blok met sell erop | placeholder |
| speler | tijdelijk een witte cirkel | placeholder |
| parallax achtergrond | bezig | zelf in piskel |
| knoppen en tekst | klaar | unity ui |

**geluid (nog niet gedaan)**
geluid bij minen en bij knoppen en achtergrond muziek.

**bronnen**
alle sprites maak ik zelf. als ik later iets van internet gebruik zet ik de bron hier.

---

## 4. technische keuzes

**unity 6**
unity is groot en oud dus er zijn veel tutorials. het heeft ook tilemaps voor de blokken en 2d lights voor het donker.

**c#**
unity gebruikt c# en dat vind ik interessanter en kan ik ook voor andere dingen gebruiken.

**waarom niet godot**
godot gebruikt zijn eigen taal gdscript die ik nergens anders voor kan gebruiken en er zijn minder tutorials.

**programma's**
unity editor, vs code, piskel voor de pixel art en github om alles op te slaan.

---

## 4b. hoe het werkt in de code

| onderdeel | script | hoe |
|---|---|---|
| lopen en springen | `PlayerMovementScript` | rigidbody beweegt de speler. springen kan alleen als je op de grond staat. |
| camera | `CameraFollowScript` | de camera volgt de speler. |
| mine maken | `MineGenerator` | vult de shaft met blokken en kiest random ore. elk blok wordt onthouden met zijn health en hardheid. |
| ore info | `OreType` | naam waarde kleur diepte en kans van een ore. |
| blok info | `MineCell` | health hardheid en ore van een blok. |
| minen | `PlayerMining` | kijkt waar je muis is en haalt health van dat blok af. bij 0 is het blok weg. |
| backpack | `Backpack` | telt je ore en hoeveel het waard is. |
| geld | `Wallet` | geld erbij of eraf. |
| verkopen | `SellZone` | als je bij de stand staat en e drukt wordt alles verkocht. |
| scherm tekst | `HUD` | laat dag geld backpack en diepte zien en meldingen. |
| upgrades | `Upgrade` en `UpgradeManager` | kopen en de stats van de speler aanpassen. |
| upgrade scherm | `ShopUI` | maakt de knoppen en opent en sluit het scherm. |
| jetpack teleport en lamp | `PlayerAbilities` | vliegen terug naar boven en de lamp. maakt het ook donker als je diep bent. |
| dagen | `DayManager` | verkoopt alles rekent profit uit en maakt een nieuwe mine. |
| achtergrond | `ParallaxLayer` | lagen bewegen langzamer mee met de camera zodat het diepte geeft. |

---

## 5. prioriteiten

**must have**
- lopen en springen ✅
- random mine met ore ✅
- minen ✅
- backpack en verkopen ✅
- 10 upgrades ✅
- parallax achtergrond (bezig)

**should have**
- eigen sprites voor ore en speler
- geluid
- end day ✅
- hoofdmenu

**could have**
- mensen die voor je werken
- story en artifacts
- opslaan
- diepere mine

**won't have**
- multiplayer
- enemies (past niet bij een rustige game)

---

## 6. planning

| week | wat | status |
|---|---|---|
| 1 | c# en unity leren en project op github zetten | klaar |
| 2 | lopen springen en camera | klaar |
| 3 | blokken tekenen mine minen backpack en verkopen | klaar |
| 3 | 10 upgrades end day en het donker | klaar |
| 4 | parallax achtergrond en sprites voor ore en speler | bezig |
| 5 | geluid testen met klasgenoten en bugs fixen | nog doen |
| 6 | documentatie afmaken en laten zien | nog doen |

**wat er veranderd is**
- ik was eerst met een ander project bezig (grappling man) maar ik ben gewisseld naar dig to the centre. ik was ook een keer alles kwijt en moest opnieuw beginnen dus nu staat alles op github.
- de map van mijn project was te diep en dat gaf errors dus ik heb het verplaatst naar `C:\Unity`.
- minen ging eerst met wasd maar nu met de linkermuisknop zodat wasd alleen voor lopen is.
- verkopen ging eerst vanzelf maar nu met e zodat je niet per ongeluk verkoopt.
- de shop was eerst een stand maar nu een knop rechtsonder want dat is sneller.
- end day is erbij gekomen zodat de mine weer vol wordt.

---

## 7. testplan

| # | test | verwacht |
|---|---|---|
| 1 | springen in de lucht | je springt niet |
| 2 | blok onder je minen | blok wordt donker en gaat kapot |
| 3 | te harde steen minen | "pickaxe too weak!" |
| 4 | minen met volle backpack | "backpack full!" en je verliest niks |
| 5 | e drukken bij de sell stand | backpack leeg en geld erbij |
| 6 | upgrade kopen zonder geld | "not enough money" |
| 7 | upgrade kopen met geld | geld eraf en level omhoog |
| 8 | upgrade op max | knop zegt max |
| 9 | end day | nieuwe mine en dag +1 |
| 10 | op een knop klikken naast een blok | er wordt niet gemined |
| 11 | twee keer play drukken | de mine is anders |

---

## 8. testrapport

**mijn eigen tests**

| test | verwacht | wat er gebeurde | wat ik deed |
|---|---|---|---|
| blokken naast elkaar | sluiten aan | gaten ertussen want de sprite had een lege rand | sprite bijgesneden naar 16x16. nu goed |
| blokken na het bijsnijden | zichtbaar | onzichtbaar | reimport en refresh. nu goed |
| springen in de lucht | niet springen | je kon oneindig springen | check gemaakt of je op de grond staat. nu goed |
| minen | blok gaat kapot | werkte wel maar je zag niks gebeuren | blok wordt nu donkerder. nu goed |
| sell tekst | leesbaar | wit op wit dus niet te lezen | tekst donker gemaakt. nu goed |
| 2 ore verkopen | geld erbij | $45 erbij | goed |
| upgrade met $0 | "not enough money" | "not enough money" | goed |
| bigger backpack kopen | backpack 15 | backpack 15 | goed |
| teleporter kopen | max | max | goed |
| end day | nieuwe mine en dag 2 | nieuwe mine $40 profit en dag 2 | goed |

**tests door klasgenoten (nog doen)**

| tester | wat getest | feedback | wat ik heb aangepast |
|---|---|---|---|
| klasgenoot 1 | | | |
| klasgenoot 2 | | | |

vragen voor de testers:
- hoe voelt het minen?
- is het duidelijk wanneer je backpack vol is?
- zijn de upgrades leuk en de prijzen eerlijk?
- snap je alles zonder uitleg?
