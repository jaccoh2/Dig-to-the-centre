# game design document: dig to the centre!

keuzedeel k0788 basis programmeren van games
software developer leerjaar 2

---

## 1. gameconcept

**genre**
2d mining game in pixel art waar je steeds verder komt door upgrades (incremental).

**doel**
je bent een poppetje en je moet graven tot het midden van de aarde. je mined ore tot je backpack vol is en dan ga je naar boven om te verkopen en upgrades te kopen zodat je dieper kan.

**einddoel**
onderaan de mine (rij 100) zit de kern van de aarde: een rij oranje blokken. als je een kernblok kapot maakt heb je gewonnen. je ziet dan een winscherm met hoeveel dagen het duurde en hoeveel geld je nog hebt. daarna kan je opnieuw spelen of stoppen. de kern zit in de hardste laag, dus je moet eerst alle pickaxe upgrades kopen. hoe sneller (in minder dagen) hoe beter.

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
de mine is 8 blokken breed en 100 blokken diep en wordt elke keer random gemaakt. er zijn 4 lagen steen en elke laag is harder. de onderste rij is de kern (het einddoel).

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
je wint als je de kern van de aarde onderaan de mine kapot maakt. je kan niet verliezen, want het is een rustige game. de uitdaging is om het in zo weinig mogelijk dagen te doen.

---

## 3. vormgeving en assets

**stijl**
pixel art van 16x16 per blok. boven is een lichtblauwe lucht met grote en kleine wolken die langzaam in de verte bewegen. hoe dieper hoe donkerder.

| asset | status | gemaakt door |
|---|---|---|
| grass block | klaar | zelf in piskel |
| dirt block | klaar | zelf in piskel |
| 4 stone blocks | klaar | zelf in piskel |
| ore | tijdelijk steen met een kleur | eigen sprites komen nog |
| sell stand | tijdelijk een blok met sell erop | placeholder |
| speler | tijdelijk een witte cirkel | placeholder |
| kern van de aarde | oranje gekleurd steenblok | zelf in unity |
| lucht met wolken | klaar | in code getekend als pixel art (`CloudBackground`) |
| parallax achtergrond met lagen | niet af | - |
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
| lucht en wolken | `CloudBackground` | maakt de lucht lichtblauw en tekent grote en kleine wolken die langzaam bewegen. ze bewegen minder mee met de camera zodat ze ver weg lijken. onder de grond wordt de lucht donker. |
| einddoel | `WinScreen` | als je een kernblok mined pauzeert de game en komt er een winscherm met dagen en geld en knoppen om opnieuw te spelen of te stoppen. |

---

## 5. prioriteiten

**must have**
- lopen en springen ✅
- random mine met ore ✅
- minen ✅
- backpack en verkopen ✅
- 10 upgrades ✅
- einddoel: de kern van de aarde bereiken ✅

**should have**
- lucht met bewegende wolken ✅
- parallax achtergrond met meer lagen (niet af, schuift naar later)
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
| 1 | c# en unity leren en project op github zetten. beginnen aan het spel poppetje maken sprites toevoegen en de gegenereerde mine toevoegen en mining en de backpack werkend laten maken.| klaar |
| 2 | upgrades shop en sell toevoegen. | klaar |
| 3 | feedback docent: einddoel, lucht met wolken, tests afmaken, bugs fixen, build, logboek | klaar |
| 3 | testen met 2 klasgenoten en hun feedback verwerken | nog doen |

**wat er veranderd is**
- ik was eerst met een ander project bezig (grappling man) maar ik ben gewisseld naar dig to the centre, omdat ik perongeluk de folder had verwijderd hierdoor moest ik overswitchen naar en nieuw project met maar 2 weken de tijd. dus nu staat alles op github.
- de map van de project was te diep en dat gaf errors aan dus die heb ik verplaatst naar `C:\Unity`.
- minen ging eerst met wasd maar nu met de linkermuisknop zodat wasd alleen voor lopen is. en het voelt en stuk fijner.
- verkopen ging eerst vanzelf maar nu met e zodat je niet per ongeluk verkoopt.
- de shop was eerst een stand maar nu een knop rechtsonder want dat is sneller.
- end day is erbij gekomen zodat de mine weer vol wordt.
- er was geen einddoel. nu is de onderste rij de kern van de aarde en win je als je die bereikt.
- de speler viel soms door de blokken heen (zie testrapport). opgelost in de physics instellingen.
- in plaats van een parallax achtergrond met lagen is er nu een lichtblauwe lucht met grote en kleine wolken die langzaam bewegen. die bewegen minder mee met de camera zodat ze ver weg lijken.
- door de lichte lucht was de witte tekst linksboven slecht te lezen. de tekst heeft nu een donkere rand.

een uitgebreider verslag van alle stappen en keuzes staat in `logboek.md`.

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
| 12 | een kernblok onderaan minen | winscherm met dagen en geld |
| 13 | play again op het winscherm | game begint opnieuw op dag 1 |
| 14 | van boven naar beneden vallen door een lange gegraven gang | je landt op de blokken en valt er niet doorheen |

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

**de rest van het testplan (week 4)**

| # | test | verwacht | wat er gebeurde | wat ik deed |
|---|---|---|---|---|
| 3 | steen van laag 2 minen met pickaxe level 1 | "pickaxe too weak!" | "pickaxe too weak!" en het blok blijft heel | goed |
| 4 | coal minen met een volle backpack (10/10) | "backpack full!" en je verliest niks | "backpack full!", backpack bleef 10/10 en $50 waard, blok bleef heel | goed |
| 8 | teleporter kopen en nog een keer klikken | knop zegt max | "teleporter lv 1/1 - max", tweede klik kost geen geld ($1000 naar $700) | goed |
| 10 | muisknop vasthouden op het upgrade scherm en op een upgrade | er wordt niet gemined | geen enkel blok is veranderd, alleen "not enough money" | goed |
| 11 | twee keer play drukken | de mine is anders | de ore zat op andere plekken | goed |
| 12 | een kernblok onderaan minen | winscherm | "you reached the centre of the earth!" met dagen en geld | goed |
| 13 | play again op het winscherm | opnieuw beginnen | game start opnieuw op dag 1 met $0 | goed |
| 14 | vallen door een lange gang | je landt op de blokken | **bug:** de speler viel door de blokken heen en uit de wereld | zie hieronder |

**bug bij test 14: door de blokken vallen**
- **wat er gebeurde:** als je van boven door een lange gang naar beneden viel ging de speler door de blokken heen.
- **oorzaak 1:** de speler is klein (0.4) en valt heel snel. de physics keek alleen per stap (discrete) en de speler sprong in één stap over de rand van een blok heen.
- **oorzaak 2:** de collider van de mine stond op outlines. dan is alleen de rand van de blokken hard en de binnenkant hol. als de speler eenmaal binnen was viel hij er helemaal doorheen.
- **oplossing:** de rigidbody2d van de speler op continuous gezet en de composite collider van de mine op polygons. daarna opnieuw getest: de speler landt netjes op de kern.

**tests door klasgenoten (moet ik nog doen)**

| tester | wat getest | feedback | wat ik heb aangepast |
|---|---|---|---|
| klasgenoot 1 (naam + datum) | | | |
| klasgenoot 2 (naam + datum) | | | |

het formulier dat ik aan de testers geef staat in `playtest formulier.md`.

vragen voor de testers:
- hoe voelt het minen?
- is het duidelijk wanneer je backpack vol is?
- zijn de upgrades leuk en de prijzen eerlijk?
- snap je alles zonder uitleg?

---

## 9. build

er is een windows build gemaakt die je zonder unity kan spelen. pak de zip uit en start `Dig to the centre.exe`.

---

## 10. ontwikkelomgeving

screenshots staan in `documentatie/screenshots`:
- `unity-editor.jpg`: de unity editor met mijn game in de game view, de hierarchy en de scripts
- `upgrade-scherm.png` en `winscherm.png`: de game zelf
