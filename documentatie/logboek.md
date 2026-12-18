# logboek: dig to the centre!

keuzedeel k0788 basis programmeren van games

in dit logboek staat wat ik per dag heb gedaan, welke keuzes ik heb gemaakt en waarom. de commits komen uit mijn github: https://github.com/jaccoh2/Dig-to-the-centre/commits/main

---

## wissel van grappling man naar dig to the centre

ik was eerst met een ander project bezig (grappling man). ik had per ongeluk de folder van dat project verwijderd, waardoor al mijn werk weg was. daardoor moest ik overstappen naar een nieuw project met maar 2 weken de tijd: dig to the centre. sindsdien staat alles op github zodat dit niet meer kan gebeuren.

2 weken voor de opleverings datum kwam ik er achter dat ik perongeluk de Folder had verwijderd met mijn keuzedeel erin. Toen ben ik meteen naar de docent toegelopen
en overlegd wat de handigste keuze was vandaar kwam ik snel op het idee van Dig to the centre sinds ik dit sorrt spellen best wel leuk vind.
---

## 25 november: project opzetten

**commit:** `4f7647c initial check-in`

- nieuw unity 6 project gemaakt met de 2d urp template (2d lights heb ik later nodig voor het donker in de mine).
- het project op github gezet met een unity `.gitignore` zodat de `Library` map er niet in komt.
- **probleem:** de map van mijn project zat te diep in mijn mappen en de paden werden te lang. dat gaf errors in unity.
- **oplossing:** project verplaatst naar `C:\Unity\Dig to the centre`.

**keuze:** unity en c# in plaats van godot, omdat er voor unity veel meer tutorials zijn en c# ook voor andere dingen te gebruiken is.

---

## 1 en 4 december: lopen, springen en camera

**commits:** `bcb490d camera and playermovement scripts` en `6a5da43 fix of camera and player in github`

- `PlayerMovementScript` gemaakt: de speler beweegt met een rigidbody2d en a/d en springt met spatie.
- `CameraFollowScript` gemaakt: de camera volgt de speler.
- **probleem:** de speler bleef aan muren plakken als je ertegenaan liep.
- **oplossing:** een physics material `NoFriction` zonder wrijving op de speler gezet.
- **probleem:** op 4 december klopte de camera en de speler niet meer in de versie op github.
- **oplossing:** de scene opnieuw goed gezet en gecommit. textmesh pro is toen ook toegevoegd voor tekst op het scherm.

---

## 11 december: de mine en de hele gameplay loop

dit was de grootste dag. ik heb de mine, minen, verkopen, upgrades en dagen gemaakt.

### de mine (`962a4db`)
- zelf blokken getekend in piskel: grass, dirt en 4 soorten steen (16x16).
- `MineGenerator` gemaakt: een shaft van 8 breed en 100 diep die elke keer random gevuld wordt.
- 4 lagen steen van 25 rijen. elke laag is harder.
- 6 soorten ore met een eigen waarde, diepte en kans.
- **keuze:** elk blok wordt in een `Dictionary` onthouden met zijn health en hardheid. zo hoef ik geen gameobject per blok te maken en blijft het snel.
- **probleem:** er zaten gaten tussen de blokken omdat de sprite een lege rand had.
- **oplossing:** sprite bijgesneden naar precies 16x16. daarna waren de blokken onzichtbaar en heb ik ze opnieuw geïmporteerd.

### minen, backpack, verkopen en hud (`119042c`)
- `PlayerMining`, `Backpack`, `Wallet`, `SellZone` en `HUD` gemaakt.
- **probleem:** je kon oneindig springen in de lucht.
- **oplossing:** een check of je op de grond staat voordat je mag springen.

### upgrades en het donker (`6e93ace`)
- 10 upgrades gemaakt met `Upgrade`, `UpgradeManager` en `ShopUI`.
- **keuze:** alle upgrades staan in één lijst in de inspector, zodat ik prijzen en levels makkelijk kan aanpassen zonder code te veranderen.
- hoe dieper je gaat hoe donkerder het wordt (2d global light). met de lamp upgrade kan je verder kijken.
- jetpack en teleporter toegevoegd.

### iteraties na zelf testen (`8d03607`, `9334132`, `8ca4394`)
- **verkopen:** ging eerst vanzelf als je bij de stand kwam. dat gebeurde per ongeluk, dus nu moet je op e drukken. er staat een "press e to sell" tekst boven de stand. de tekst was eerst wit op wit en niet te lezen, dus die is donker gemaakt.
- **minen zichtbaar:** je zag niet hoe ver je was met minen. nu wordt een blok donkerder tot hij kapot gaat.
- **minen met de muis:** minen ging eerst met wasd, maar dan liep je ook. nu mine je met de linkermuisknop in de richting van je muis en is a/d alleen voor lopen.
- **end day:** de mine werd leeg en je kon niks meer doen. nu is er een end day knop die je backpack verkoopt, je profit laat zien en een nieuwe mine maakt.
- **shop:** de shop was eerst een stand in de wereld, maar nu een knop rechtsonder omdat dat sneller is.

### game design document (`6f3e836`, `b895648`)
- gdd geschreven en daarna simpeler gemaakt zodat het beter leest.

---

## 18 december: feedback van de docent verwerken

feedback die ik kreeg: er miste een duidelijk einddoel, playtests met klasgenoten, een build, het logboek, testresultaten en screenshots.

- **einddoel toegevoegd:** de onderste rij van de mine is nu de kern van de aarde (oranje blokken). als je een kernblok kapot maakt heb je gewonnen en zie je een winscherm met hoeveel dagen het duurde en hoeveel geld je hebt. je kan opnieuw spelen of stoppen.
  - **waarom zo:** de game heet dig to the centre, dus het middelpunt bereiken past het best. je hebt alle pickaxe upgrades nodig voor de laatste laag, dus je moet de hele upgrade loop doorlopen om te winnen.
- **lucht en wolken:** de achtergrond is nu lichtblauw met grote en kleine pixel art wolken die langzaam in de verte bewegen. ze bewegen minder mee met de camera dan de wereld, zodat ze ver weg lijken.
  - **probleem:** onder de grond zag je naast de mine ook lichtblauw. **oplossing:** de lucht wordt donker hoe dieper de camera gaat.
  - **probleem:** de witte tekst linksboven was niet te lezen voor een witte wolk. **oplossing:** de tekst heeft een donkere rand gekregen.
- **testen:** de overige tests uit het testplan gedaan (zie gdd, testrapport). daarbij vond ik een bug: de speler kon door de blokken heen vallen. dat kwam door de physics instellingen (discrete en outlines). nu staat het op continuous en polygons.
- **build:** een windows build gemaakt die je zonder unity kan spelen.
- **screenshots:** van de ontwikkelomgeving in `documentatie/screenshots`.
- **gdd bijgewerkt:** zodat het klopt met de game (de wolken staan erin, de parallax met meerdere lagen is niet af en staat bij should have).

---

## playtests met klasgenoten

ik heb helaas nog geen testen kunnen doen omdat ik ziek was op  vrijdag 18 december de inlever datum. mijn plan was om op die dag testen de doen
---

## wat ik heb geleerd

- **alles op github zetten:** ik ben één keer alles kwijtgeraakt. sindsdien commit ik na elk stukje dat werkt.
- **zelf testen:** veel dingen leken goed in mijn hoofd, maar tijdens het spelen bleek het anders (per ongeluk verkopen, niet zien dat je mined). kleine aanpassingen maken veel verschil.
- **simpel houden:** ik had meer ideeën (werkers, story, opslaan), maar die heb ik bewaard voor later zodat de basis eerst af is.
