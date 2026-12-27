# Adding to Hard Burn from another mod

Almost everything here needs XML and nothing else. The last section is for C#.

Each part below has an example, a table of the fields worth setting with what you get if you leave them out, and a list of what goes wrong. The examples come from two small mods here, and both of them load and play:

- [`examples/HardBurnExample`](examples/HardBurnExample) is XML only: a pirate boat, a trader, a station with beds, a refit, a gun, a room for the yard, a story and a big event.
- [`examples/HardBurnExampleCode`](examples/HardBurnExampleCode) adds a need, an effect and an event for stories in C#.

Copy one into RimWorld's `Mods` folder, change the names and take out what you don't want. Hard Burn's own defs, in `1.7/Defs`, are the best reference after that.

| You want to add | Go to |
|---|---|
| A pirate, a trader or another ship | [Ships](#ships) |
| Who a ship is when it calls | [Contacts](#contacts) |
| Ships that live in the world | [Its place in the world](#its-place-in-the-world) |
| A kind of station | [Stations](#stations) |
| Beds to rent there | [Beds to rent](#beds-to-rent) |
| A gun or another part for the ship | [Ship kit](#ship-kit) |
| Work for the shipyard to do | [Refits](#refits) |
| A room for the shipyard to sell | [Rooms for the yard](#rooms-for-the-yard) |
| A story | [Stories](#stories) |
| Something that changes the whole region | [Big events](#big-events) |
| Sounds | [Sounds](#sounds) |
| Anything in C# | [With C#](#with-c) |

## Before you start

**About.xml** has to name Hard Burn, so that yours loads after it:

```xml
<modDependencies>
  <li>
    <packageId>cjessop.hardburnoverhaul</packageId>
    <displayName>Hard Burn</displayName>
  </li>
</modDependencies>
<loadAfter><li>cjessop.hardburnoverhaul</li></loadAfter>
```

**Names.** Put a prefix of your own before every `defName`. The examples use `HBX_`. Hard Burn's own is `HB_`, so leave that one alone. Its def types are written with the namespace: `<HardBurn.HB_ShipClassDef>`.

**Changing Hard Burn's own defs.** Use patches, as with any mod. Its lists are plain lists, so `PatchOperationAdd` on one of them is enough.

**Finding mistakes.** Turn on development mode, start the game and read the log. Hard Burn checks its own def types when the game starts and says what's wrong, with the def's name in front: `Config error in HBX_Snapper: legend key 'G' has no <thing>`. RimWorld itself reports a field that doesn't exist (`doesn't correspond to any field`) and a def that can't be found (`Could not resolve cross-reference`). Fix the first error first, since one missing def can cause several more.

**Trying it.** The debug actions under *Hard Burn* start most things at once. The ones for each part are named below.

**Saves.** A def that's in use when a player removes your mod leaves errors in their save. Don't rename a `defName` after you've released it.

## Ships

A ship is an `HB_ShipClassDef`: a drawing, a crew, and how well it flies and fights. This one is a small pirate.

```xml
<HardBurn.HB_ShipClassDef>
  <defName>HBX_Snapper</defName>
  <label>snapper</label>
  <description>A pirate boat with one gun, a good drive and very little armour.</description>
  <hullDef>GravshipHull</hullDef>
  <livery>HB_Livery_Pirate</livery>
  <doctrine>HBX_Doctrine_Snapper</doctrine>
  <points>200</points>
  <commonality>0.6</commonality>
  <thrustG>3.2</thrustG>
  <maxG>4</maxG>
  <sensorStrengthKm>8</sensorStrengthKm>
  <escapeSeconds>60</escapeSeconds>
  <crew>
    <li><kind>Pirate</kind><count>2</count></li>
    <li><kind>Mercenary_Gunner</kind><count>1</count></li>
  </crew>
  <blueprint>
    <li>########.......</li>
    <li>#++++++#####...</li>
    <li>#++++T+#++++##.</li>
    <li>#++++++#+B+++##</li>
    <li>#++R+++D+++++P#</li>
    <li>#++++++#++G++##</li>
    <li>#w++++m#1+++##.</li>
    <li>#++++++#####...</li>
    <li>########.......</li>
  </blueprint>
  <legend>
    <li><key>R</key><thing>HB_FusionReactor</thing></li>
    <li><key>T</key><thing>HB_AirReserveTank</thing><rotation>0</rotation></li>
    <li><key>B</key><thing>PilotConsole</thing><rotation>0</rotation></li>
    <li><key>G</key><thing>HB_TurretRailgun</thing></li>
    <li><key>P</key><thing>HB_PDC</thing></li>
```

### The drawing

`blueprint` is the ship from above with **the bow to the right**. Each letter is one cell.

| Sign | What it is |
|---|---|
| space or `.` | Outside the ship |
| `+` | Deck |
| `#` | Hull |
| `D` | A bulkhead door |
| anything else | A part, from `legend` |

A part's letter goes on one cell, and the other cells it covers stay `+`. For a part two cells square that hasn't been turned (`<rotation>0</rotation>`), the letter is at the lower left as drawn. Leave a cell of deck in front of a console.

| In `legend` | What it does | Left out |
|---|---|---|
| `key` | The letter. One character. | an error |
| `thing` | The building it stands for | an error |
| `stuff` | What it's made of | steel, if it can be |
| `rotation` | 0 up, 1 towards the bow, 2 down, 3 towards the stern | 1 |
| `contents`, `contentsCount` | What lies on it, for a shelf | nothing |

Put in a reactor, a pilot console and an air tank. Couches, oxygen pumps, lamps, cables, lockers with patch kits and a fire-control console are added for you if the drawing has none.

To give a room its own floor, list it in `floors` (needs Hard Burn 1.0.2). `key` is the letter of a part in that room, and the floor reaches to the walls and doors around it:

```xml
<floors>
  <li><key>B</key><floor>SterileTile</floor></li>
</floors>
```

To draw one in the game, build it as your own ship and use *Blueprint: export this map's ship as a ship class*, which writes the XML to the log.

### The rest of the ship

| Field | What it does | Left out |
|---|---|---|
| `doctrine` | How it fights: see below | an error |
| `crew` | Who flies it. Each has `kind`, `count`, and an `outfit` if you like. | an error, unless it's a station |
| `passengers` | People aboard who don't fight. `countMax` makes the number vary. | none |
| `hostile` | It opens fire on sight | true |
| `traderKind` | What it sells. Only a ship that isn't hostile trades. | nothing |
| `points` | How much of a threat it is. The storyteller's points are spent on this. 0: it's never picked for an attack. | 300 |
| `commonality` | How often it's picked, beside the others that fit. 0: never by chance. | 1 |
| `contactKind` | See [Contacts](#contacts) | `Auto` |
| `hullDef` | What the hull is made of | Odyssey's gravship hull |
| `livery` | Its colours, an `HB_LiveryDef`: `HB_Livery_Pirate`, `HB_Livery_Trader` and the rest in `HB_Liveries.xml` | unpainted |
| `faction` | Whose ship it is | pirates |
| `thrustG` | How hard it can burn, in g | 2.5 |
| `maxG` | How hard its captain will burn | 3 |
| `massTonnesPerCell` | Mass for each cell of the drawing | 3 |
| `reactionMassFraction` | How much of its mass is fuel for the drive | 0.4 |
| `sensorStrengthKm` | How far it sees | 10 |
| `hullSignature` | How well it shows on sensors with the drive off, beside other ships its size | 1 |
| `escapeSeconds` | How long it must keep clear to get away | 90 |
| `attackGoodwill` | Goodwill lost with its faction if you attack it | 40 |
| `podCapacity` | Boarders in each pod | 4 |
| `fireControl` | Whether a fire-control console is added for you | true |
| `crewSuited` | The crew have vac suits | true |
| `passengersSuitedChance` | The chance that a passenger has one | 1 |
| `fittings` | Furniture put in for you: `thing`, `count`, `zone` (`Any`, `Bow`, `Amidships`, `Stern`), `againstWall` | none |
| `cellsPerLamp`, `roomsPerLocker`, `roomsPerOxygenPump`, `patchKitsPerLocker` | How much of each is added for you | 16, 3, 2, 4 |

### How it fights

```xml
<HardBurn.HB_DoctrineDef>
  <defName>HBX_Doctrine_Snapper</defName>
  <label>snapper</label>
  <description>Stays at half its gun's range and leaves early.</description>
  <preferredRangeFraction>0.5</preferredRangeFraction>
  <retreatIntegrity>0.7</retreatIntegrity>
  <surrenderIntegrity>0.35</surrenderIntegrity>
  <surrenderCrew>0.4</surrenderCrew>
```

You can also use one of Hard Burn's own (`HB_Doctrine_Trader`, and the others in `HB_Ships.xml` and `HB_Ships_Small.xml`).

| Field | What it does | Left out |
|---|---|---|
| `preferredRangeFraction` | The range it tries to keep, as a share of its best gun's | 0.5 |
| `kiteInsideFraction` | Nearer than this share, it backs away while firing | 0: never |
| `retreatIntegrity` | It leaves when the ship is worse off than this (1 is whole) | 0.5 |
| `surrenderIntegrity` | It gives up when the ship is worse off than this and can't run | 0.2 |
| `surrenderCrew` | It gives up when less than this share of its crew can still work | 0.25 |
| `evades` | It dodges | true |
| `boards` | It sends boarders | false |
| `ramSpeed` | It rams, at this many metres a second | 0: never |
| `fleeInsideKm` | It runs if we come nearer than this | 0: never |
| `runWhileReloading` | It opens the range while its tubes reload | false |
| `holdFireUntilFiredOn` | It never shoots first | false |
| `stationary` | It can't move. For stations. | false |
| `targetPriority` | What it aims at, first choice first: `Weapons`, `Drive`, `Reactor`, `Sensors`, `Bridge`, `PointDefense`, `FireControl`, `Radiators`, `ECM`, `LifeSupport` | `Weapons` |
| `torpedoLoads` | Which torpedo to load and when: `<li><ammo>HB_Torpedo_EMP</ammo><when>FoeDefended</when></li>`. `when` is `Always`, `FoeDefended`, `FoeArmed`, `FoeDamaged`, `FoeHelpless` or `FoeDecoys`, and the first that applies is used. | whatever is aboard |

The fields that start with `strike`, `mineRun`, `grapple`, `pair` and `machine` belong to particular ships (the lurker, the minelayer, the salvagers, the mechanoids). They change a good deal more than range, so copy the whole doctrine if you want one.

**Trying it.** *Engagement: fight ship class...* starts a fight with it. *Contact: add one (pick kind and ship)...* puts it on the sensors. *Encounter: ship class odds by threat points* lists how often each one would be picked.

**What goes wrong**

| You see | Because |
|---|---|
| `blueprint uses 'x' with no legend entry` | A letter in the drawing isn't in `legend` |
| `the drawing uses that sign already` | A `key` is one of `.`, `+`, `#`, `D` or a space |
| `no <doctrine>`, `no <crew>` | Without them it can't fight or fly |
| `it has a <traderKind> but it's hostile` | Add `<hostile>false</hostile>` |
| It never comes, and there's no error | `points` or `commonality` is 0, or the points are more than your colony is worth yet. Look at the odds with the debug action above. |
| It gives up at once | Its reactor isn't joined to the rest, or the crew can't reach the console. Check that every room has a door. |

## Contacts

A ship on the sensors is a contact, and the player can hail it, trade with it, dock with it or shoot at it. You don't define contacts. What a ship is like as a contact follows from its class.

| The ship has | It comes as |
|---|---|
| `hostile` true, `points` and `commonality` over 0 | A pirate who's after us, or one passing |
| `hostile` false and a `traderKind` | A trader. It can also be the ship in a convoy, or the one pirates are robbing. |
| `contactKind` `Refugee` | Refugees, sometimes with pirates behind them |
| `contactKind` `Civilian` | A civilian ship that may have a job for us |
| `contactKind` `Escort`, `points` over 0 | A warship with a convoy |
| `hostile` false, `points` over 0 | It can also be the ship in a distress call |

Here's a trader. Only what differs from the pirate is shown.

```xml
  <defName>HBX_ProvisionBoat</defName>
  <label>provision boat</label>
  <description>A slow boat that sells food to ships.</description>
  <hullDef>GravshipHull</hullDef>
  <livery>HB_Livery_Trader</livery>
  <doctrine>HB_Doctrine_Trader</doctrine>
  <hostile>false</hostile>
  <traderKind>HBX_Trader_Provisions</traderKind>
```

`traderKind` is RimWorld's own `TraderKindDef`. Give it `<orbital>true</orbital>` and `<commonality>0</commonality>`, or the game will also send it as an ordinary orbital trader.

**What goes wrong.** A ship that isn't hostile and has nothing to sell is reported at start-up, since the only way it could come is as a distress call. Give it a `contactKind`.

## Its place in the world

Ships and stations live in the region and go about their business whether or not the player is watching. The lists are in `HB_World`, and you add to them with a patch.

```xml
<Operation Class="PatchOperationAdd">
  <xpath>Defs/HardBurn.HB_WorldDef[defName="HB_World"]/fleet/li[trade="Pirate"]/classes</xpath>
  <value><li>HBX_Snapper</li></value>
</Operation>
```

A ship class in one of these lists can be the ship of a captain the player meets again and again. The trades are `Hauler`, `Exotic`, `Arms`, `Liner`, `Courier`, `Prospector`, `Patrol`, `Pirate` and `Refugee`. A class in no list still turns up by chance, but nobody in the world flies it.

A station needs a role, which says what it makes and what it runs short of:

```xml
<Operation Class="PatchOperationAdd">
  <xpath>Defs/HardBurn.HB_WorldDef[defName="HB_World"]/roles</xpath>
  <value>
    <li>
      <station>HBX_StationKind_Chandlery</station>
      <draw>1.2</draw>
      <makes><li>Food</li></makes>
      <needs><li>Parts</li></needs>
    </li>
  </value>
</Operation>
```

| Field | What it does | Left out |
|---|---|---|
| `makes`, `needs` | `Food`, `Fuel`, `Ore`, `Medicine`, `Parts`, `Luxuries` | nothing, so few haulers call |
| `draw` | How much traffic it gets, beside an ordinary station's 1 | 1 |
| `outlaw` | Pirates use it as a port | false |
| `patrolBase` | Patrols work from it | false |
| `always` | Every region has one | false |
| `travelDays` | It moves to another orbit after this many days | it stays |

Regions are filled when a game starts. In a game that's already running, a new kind of station turns up when the player flies somewhere new.

## Stations

A kind of station takes four defs: the station, its plan, what it sells and its mark on the orbit map. [`Station.xml`](examples/HardBurnExample/1.7/Defs/Station.xml) has all four for a ship chandlery.

```xml
<HardBurn.HB_StationDef>
  <defName>HBX_StationKind_Chandlery</defName>
  <label>ship chandlery</label>
  <description>A shop for ships. It sells food, medicine and warm clothes.</description>
  <tradeNote>Food and clothes at fair prices. They pay well for components.</tradeNote>
  <shipClass>HBX_Station_Chandlery</shipClass>
  <worldObject>HBX_OrbitPlace_Chandlery</worldObject>
  <commonality>0.8</commonality>
  <days>10~16</days>
  <factions>
    <li>OutlanderCivil</li>
    <li>OutlanderRough</li>
  </factions>
  <names>
    <li>Harker's Stores</li>
    <li>The Long Counter</li>
    <li>Fourth Quay</li>
  </names>
  <people>
    <li>
      <kind>Town_Trader</kind>
      <label>chandler</label>
      <anchor>o</anchor>
      <radius>3</radius>
      <work>Desk</work>
      <trades>true</trades>
      <neverJoins>true</neverJoins>
      <talk>Official</talk>
      <posts><li>Table2x2c</li></posts>
    </li>
```

**Its plan** is an `HB_ShipClassDef` like a ship's, with `<points>0</points>`, `<commonality>0</commonality>`, `<hostile>false</hostile>`, `<contactKind>Civilian</contactKind>`, a `traderKind` and `<doctrine>HB_Doctrine_Station</doctrine>`. It needs no crew.

**Its mark on the map** is RimWorld's `WorldObjectDef` with `ParentName="HB_OrbitPlaceBase"`. `expandingIconTexture` can be one of Hard Burn's, in `Common/Textures/UI/HB/Places`.

| Field | What it does | Left out |
|---|---|---|
| `shipClass`, `worldObject` | Its plan and its mark on the map | an error |
| `factions` | Who runs it, first choice first. One that isn't at war with us is used. | an error |
| `names` | A name is picked and kept. Give several if there can be more than one. | an error |
| `people` | Who's aboard: see below | an error |
| `services` | What it does for us: see below | nothing |
| `tradeNote` | One line on its trade, for the letter when we arrive | none |
| `commonality` | How often one turns up, beside other kinds | 1 |
| `days` | How long one found by chance stays in these orbits | 10~16 |
| `music` | `StationWarm`, `StationRough` or `StationGrand` | `StationWarm` |
| `jobChance`, `contractShare` | The chance of work, and how much of it is contracts | 0.6, 0.5 |
| `deliveries` | Goods seen being carried in | none |
| `visitors` | Kinds of people who come in on shuttles | none |
| `rhythm` | How its day goes: `port`, `yard`, `bar`, `mine`, `resort`, `fuel`, `lab`, `hospice`, `prison`, `monastery` or `picket` | an ordinary day |

**Services.** `Trade`, `Jobs`, `Rumours`, `Hire`, `BountyBoard`, `Brawls`, `Trouble`, `DockFee`, `ShoreLeave`, `Guards`, `Repair`, `Refuel`, `Refit`, `Treatment`, `Prisoners`, `ResearchData`. Each has its own prices and times in the same def, for instance `rumourCost` 60, `dockFee` 0, `repairSilverPerHp` 0.5, `refuelSilverPerUnit` 1.6, `treatPerInjury` 15 and `researchDataCost` 350. `Trouble` also needs a `trouble` (`Creatures` or `Accident`). Hard Burn's own station for each is the one to copy from, in `HB_Stations.xml`.

**People**

| Field | What it does | Left out |
|---|---|---|
| `kind` | RimWorld's `PawnKindDef` | an error |
| `label` | What they're called aboard | their work |
| `count`, `countMax` | How many | 1 |
| `anchor`, `radius` | The letter in the plan they stay near, and how near | anywhere, 4 |
| `work` | `Wander`, `Work`, `Desk`, `Patron`, `Bartender`, `Guard`, `Doctor`, `Patient`, `Cleaner` | `Wander` |
| `posts`, `postRange`, `sameRoom` | The buildings they work at, how far off, and whether only in that room | none, 10, false |
| `trades` | They keep the shop: right-click them to trade | whoever's at a desk |
| `cook`, `serves` | They cook, or carry this to people's tables | |
| `hireable` | They're for hire | false |
| `neverJoins` | They'd never sign on with us | false |
| `talk` | Whose lines they say: `Official`, `Yardhand`, `Cook`, `Miner`, `Dockhand`, `Regular` and the other `HB_Talk_` keys in the language files | by their `work` |
| `gossip` | How much they hear | 1 |
| `crew` | Their hours: `Day`, `Split`, `Late`, `Evening`, `AllNight`, `Guest`, `None` | by their `work` |
| `suited` | They have a vac suit | false |
| `outfit` | What they wear | as their kind does |
| `onlyFor`, `otherwise` | Only with this faction in charge, and who's there if it isn't | always |
| `transient` | They may be gone by the next visit | false |

**Trying it.** *Stations: arrive at a station now...*, then *Stations: dock at the station here*. *Stations: log the people aboard at work* says what each of them is doing.

**What goes wrong**

| You see | Because |
|---|---|
| `stands by 'x', which isn't in the plan` | An `anchor` has no such letter in the drawing |
| `it offers Trade, but ... has no <traderKind>` | The `traderKind` goes on the plan, not on the station |
| `has <points>, so it's also drawn as an ordinary ship` | Give the plan 0 points |
| People stand about and do nothing | No building from `posts` is within `postRange` of their `anchor` |

## Beds to rent

```xml
<HardBurn.HB_LodgingDef>
  <defName>HBX_Lodging_Chandlery</defName>
  <station>HBX_StationKind_Chandlery</station>
  <bunkKeys>I</bunkKeys>
  <bunkPrice>5</bunkPrice>
  <where>behind the store</where>
  <hosts><li>0</li><li>1</li></hosts>
  <bunkSaid>
    <li>Second door on the left, {0}. Breakfast is on the shelf in the mess.</li>
  </bunkSaid>
</HardBurn.HB_LodgingDef>
```

| Field | What it does | Left out |
|---|---|---|
| `station` | Whose beds they are | an error |
| `bunkKeys`, `roomKeys` | The letters in the station's plan that are beds to let: bunks, and rooms of one's own. The station's own people never sleep in these, so give them other letters. | none |
| `bunkPrice`, `roomPrice` | Silver a night | an error if there are such beds |
| `where` | Where they are, as in "behind the store" | an error |
| `none` | Why there's nowhere to sleep, for a station with no beds to let | an error if there are none |
| `hosts` | Who hands them out, by their place in the station's `people`, counted from 0 | 0 |
| `bunkSaid`, `roomSaid` | What they say. {0} is the person whose bed it is. | nothing |
| `bunk`, `bunks`, `room`, `rooms` | What they're called | bunk, bunks, room, rooms |
| `bunkThought`, `roomThought` | A thought in the morning | none |

**Trying it.** Dock, then *Beds: what's to let here*.

**What goes wrong.** A letter that isn't in the plan, or isn't a bed there, is reported at start-up.

## Ship kit

A gun is an ordinary building with `ParentName="HB_ShipWeaponBase"` and one component of ours. The whole of this one is in [`Gun.xml`](examples/HardBurnExample/1.7/Defs/Gun.xml).

```xml
<li Class="HardBurn.CompProperties_HBShipWeapon">
  <role>Kinetic</role>
  <projectile>HBX_Slug_Light</projectile>
  <fireSound>HBX_Shot_LightCannon</fireSound>
  <topTexPath>Things/Building/HB/TurretRailgun_Top</topTexPath>
  <topDrawSize>(2.4,2.4)</topDrawSize>
  <muzzleSpeed>4000</muzzleSpeed>
  <cooldownSeconds>4</cooldownSeconds>
  <sigmaMilliradians>0.2</sigmaMilliradians>
  <maxRangeKm>35</maxRangeKm>
  <arcHalfWidthDeg>135</arcHalfWidthDeg>
  <heatPerShotMJ>1.5</heatPerShotMJ>
  <encounterPoints>40</encounterPoints>
</li>
```

| Field | What it does | Left out |
|---|---|---|
| `role` | `Kinetic`, `PointDefense`, `Torpedo`, `Decoy`, `Laser`, `BoardingPod`, `MineLayer` | `Kinetic` |
| `projectile` | What it fires, an `HB_ProjectileDef` | an error, for a role that needs one |
| `muzzleSpeed` | Metres a second | 5000 |
| `cooldownSeconds` | Between shots | 6 |
| `sigmaMilliradians` | How far shots stray. Smaller is better. | 0.15 |
| `maxRangeKm` | | 60 |
| `salvo` | Shots at a time | 1 |
| `ammoPerShot` | Taken from the magazine for each. The magazine is RimWorld's `CompProperties_Refuelable`. 0: it needs none. | 1 |
| `arcHalfWidthDeg` | How far it turns each way from where it faces | 135 |
| `spinal`, `spinalArcHalfWidthDeg` | It can't turn, so the ship has to | false, 3 |
| `heatPerShotMJ` | Heat put into the ship | 2 |
| `minHitChance` | It holds fire below this chance to hit | 0 |
| `encounterPoints` | How much stronger it makes a player's ship look to pirates | 0 |
| `topTexPath`, `topDrawSize`, `topColor` | The part that turns | none, (2.7,2.7), white |
| `fireSound` | | silent |
| `torpedoAccel`, `torpedoFuelSeconds`, `torpedoLaunchSpeed`, `seekerQuality` | For torpedoes | 200, 40, 300, 0.7 |
| `pdcKillChance` | For point defence | 0.3 |
| `decoyLifetime`, `decoySignature` | For decoys | 40, 200 |

**What it fires**

```xml
<HardBurn.HB_ProjectileDef>
  <defName>HBX_Slug_Light</defName>
  <label>light slug</label>
  <description>A 25 mm slug.</description>
  <penetrationMm>70</penetrationMm>
  <massKg>0.8</massKg>
  <speed>4000</speed>
  <calibreMm>25</calibreMm>
  <spallFragments>6</spallFragments>
  <pawnDamage>40~90</pawnDamage>
</HardBurn.HB_ProjectileDef>
```

| Field | What it does | Left out |
|---|---|---|
| `penetrationMm` | Armour it goes through | 100 |
| `massKg`, `calibreMm`, `speed` | How hard it hits and how big a hole it makes | 2, 40, 5000 |
| `explosiveKg` | A warhead | 0 |
| `delayedFuze` | It goes off behind the first plate | false |
| `empRadiusCells`, `empSeconds` | It knocks machines out for a while | 0 |
| `homesOnDrive` | A torpedo that follows the target's drive | false |
| `spallFragments`, `spallHalfAngleDeg`, `spallRangeCells` | Splinters inside the hull | 10, 30, 4 |
| `pawnDamage`, `pawnArmorPenetration` | For somebody in the way | 60~140, 2 |

**Other parts.** These components go on a building with `CompProperties_Power`:

| Component | What it is | Fields, and what they are if left out |
|---|---|---|
| `HardBurn.CompProperties_HBShipSystem` | Any part a ship can lose in a fight | `system` (`Reactor`, `Drive`, `Sensors`, `FireControl`, `PointDefense`, `ECM`, `Bridge`, `Radiators`, `LifeSupport`); `heatWatts` 0; `radiatorWatts` 0; `sensorKm` 0; `ecmStrength` 0; and for a console `stationRole` (`Pilot`, `Gunner`, `Sensors`, `Engineer`) and `unmannedFactor` 0.5 |
| `HardBurn.CompProperties_HBReactor` | A reactor that can fail | `failingBelow` 0.6, `blastBaseRadius` 4, `blastMaxRadius` 14, `blastDamage` 250, `stabiliseTicks` 600 |
| `HardBurn.CompProperties_HBHeatSinkCloak` | A cloak | `sinkMJ` 300 |
| `HardBurn.CompProperties_HBTractorBeam` | A tractor beam | `forceMN` 3, `rangeKm` 3 |

A thruster from another mod counts as a drive once it has `<li Class="HardBurn.HB_ThrusterExtension"><thrustN>2000000</thrustN></li>` in its `modExtensions`.

**In the shops.** The shipyard sells every part a player could build on a ship's deck. To put one in a trader's stock as well, patch the trader, as [`World.xml`](examples/HardBurnExample/1.7/Patches/World.xml) does. For that it needs `minifiedDef` and a `thingCategories`.

**Trying it.** Build it with god mode on, fill its magazine and use *Engagement: fight ship class...*.

**What goes wrong**

| You see | Because |
|---|---|
| `a Kinetic weapon with no <projectile>` | |
| `it uses ammunition (ammoPerShot) but has no CompProperties_Refuelable` | |
| `it's never switched on` | It has no `CompProperties_Power` |
| It never fires, and there's no error | The hull is in its arc, or the magazine is empty. Select it and read the reason in the panel. |

## Refits

A refit is work a shipyard does to every part of one kind that the ship has. The part keeps it when it's moved or sold.

```xml
<HardBurn.HB_RefitDef>
  <defName>HBX_Refit_Lagging</defName>
  <label>reactor lagging</label>
  <description>The yard wraps the reactor in heat shielding. It gives off less heat and makes a little less power.</description>
  <tradeOff>Less power from the same reactor.</tradeOff>
  <part>Reactor</part>
  <adjective>lagged</adjective>
  <partLabel>reactor</partLabel>
  <partLabelPlural>reactors</partLabelPlural>
  <effectLine>-20% waste heat, -5% power</effectLine>
  <order>50</order>
  <callOutFee>250</callOutFee>
  <pricePerPart>400</pricePerPart>
  <baseHours>2</baseHours>
  <hoursPerPart>5</hoursPerPart>
  <valuePerPart>250</valuePerPart>
  <reactorHeatFactor>0.8</reactorHeatFactor>
  <powerFactor>0.95</powerFactor>
</HardBurn.HB_RefitDef>
```

| Field | What it does | Left out |
|---|---|---|
| `part` | `Reactor`, `Thruster`, `FuelTank`, `ArmourWall`, `Sensor`, `Gun`, `Pdc`, `MineLayer`, `Cloak`, `Tractor` | `Reactor` |
| `adjective`, `partLabel`, `partLabelPlural` | For the part's name, "fusion reactor (lagged)", and for counting | an error |
| `effectLine`, `tradeOff` | What it does to one part, and what it costs besides silver | blank |
| `callOutFee`, `pricePerPart` | Silver | 200, 500 |
| `baseHours`, `hoursPerPart` | Hours docked | 2, 4 |
| `valuePerPart` | Added to the part's market value | 0 |
| `dryMassPerPartT` | Tonnes added for each part | 0 |
| `badgeColour`, `order` | Its mark on the map, and its place in the list | amber, 0 |

What it changes depends on the part, and a figure for the wrong part does nothing:

| Part | Figures |
|---|---|
| `Reactor` | `powerFactor`, `reactorHeatFactor` |
| `Thruster` | `thrustFactor`, `exhaustFactor` |
| `FuelTank` | `reactionMassFactor` |
| `ArmourWall` | `armourFactor` |
| `Sensor` | `sensorKmAdd` |
| `Gun` | `sigmaFactor` (below 1 is more accurate) |
| `Pdc` | `pdcFactor` |
| `MineLayer`, `Cloak`, `Tractor` | `kitFactor` |

**Trying it.** *Refits: install one now on every part...*

**What goes wrong.** A figure for another part, or none at all, is reported at start-up. Write the `effectLine` yourself: it isn't worked out from the figures, so keep them the same.

## Rooms for the yard

A section is a whole room, or anything else with walls, that a shipyard sells ready made. The player picks it under *Rooms* in the yard's window and attaches it to the outside of the ship. It's a def, `HardBurn.HB_ShipSectionDef`, and needs no code. The mod's own are in `1.7/Defs/Misc/HB_ShipSections.xml`.

You draw it in letters, as seen from above. **Outwards is up.** The bottom row lies along the ship's own hull, and the `D` in it is where the door is cut.

```xml
<HardBurn.HB_ShipSectionDef>
  <defName>HBX_Section_Chapel</defName>
  <label>chapel</label>
  <description>Two benches and a lectern.</description>
  <use>A small chapel.</use>
  <order>200</order>
  <rows>
    <li>.#####.</li>
    <li>##+L+##</li>
    <li>#+++++#</li>
    <li>#h+bb+#</li>
    <li>###D###</li>
  </rows>
  <legend>
    <li><key>L</key><thing>Lectern</thing><stuff>Steel</stuff><rotation>2</rotation></li>
    <li><key>b</key><thing>Couch</thing><stuff>Cloth</stuff></li>
    <li><key>h</key><thing>Heater</thing></li>
  </legend>
  <fittings>
    <li><thing>WallLamp</thing><at>(2, 1)</at></li>
    <li><thing>OxygenPump</thing><at>(5, 2)</at><rotation>1</rotation></li>
  </fittings>
  <floor>MetalTile</floor>
</HardBurn.HB_ShipSectionDef>
```

| Field | What it is |
|---|---|
| `rows` | The drawing. `.` nothing, `+` deck, `#` hull, `D` the door (one, in the bottom row), and any other letter a part from the legend. Write a part's letter on every cell it covers. |
| `legend` | What each letter is: `thing`, and optionally `stuff` and `rotation`. A letter used for more than one part is read off in blocks of the part's size, so a row of three beds can all be `b`. One that faces the other way needs a letter of its own. |
| `fittings` | What hangs on a wall (lamps, oxygen pumps). `at` is the cell it's in as (column, row), and the top row is 0. `rotation` says which side of that cell the wall is on. |
| `rotation` | 0 up, 1 right, 2 down, 3 left, as drawn. |
| `use` | A few words shown on its card in the yard's window. |
| `order` | Its place in the list. Hard Burn's own sections use 10 to 120. |
| `floor` | A floor for the whole section. Leave it out for bare deck. |
| `door` | The door where it joins the ship. Leave it out for an emergency bulkhead. |
| `hull` | What its walls are made of. Leave it out and they're the same as the ship's. |

**What's done for you.** Cables are laid to every part that takes power, and joined to the ship's own. The hull joins up with the ship's, the corners are cut off as Odyssey does it, and the roof is built. The price is worked out from the parts. The player can turn and flip the section without any extra work from you.

**What it needs.** An oxygen pump, a heater and a light, a way to walk from the door to everything that's used, and hull all round. Leave out corner cells (`.`) and put hull inside them, as in the drawing, to give it the sloped corners of a ship. Thrusters go at an end, outside the hull, with their exhaust clear. A section with thrusters turns itself so that they point astern.

**Checking it.** Turn on development mode and use *Yard: log this ship as the yard sees her* in the debug actions. It lists every section with what's wrong with the drawing, whether it fits the ship on the screen, and what its parts are worth. *Yard: open the board here (free)* opens the window anywhere, and *Yard: finish the whole order* builds everything you've ordered at once. A section that's drawn wrong is left out of the list, and the log says why at start-up.

**What the yard sells.** `HB_YardDef` (`1.7/Defs/Misc/HB_Yard.xml`) holds the prices and the build menu's categories it sells from. Anything in those categories that a player could build on a ship's deck is sold automatically, researched or not. Vents, coolers and parts that need ground under them are left out, and so are parts made of something that can't be traded. Add your own category to `categories` with a patch. `never` keeps a thing off the list and `also` puts one on it. `restricted` lists the things a yard only fits for a player who has researched them or has Trusted standing there.

## Stories

A story is a def in which a person wants something, the player answers, and something in the world changes. There's one in the example mod, in [`Stories.xml`](examples/HardBurnExample/1.7/Defs/Stories.xml).

Three things go wrong most often:

- **It never starts, and there's no error.** *Stories: list running, and why the others aren't* gives the reason for each one.
- **It stops halfway.** Every step has to lead somewhere: `go`, `choices`, an `on`, or `<end>true</end>`. A step that waits for something needs a `clock` and a `late` as well, in case it never happens.
- **Someone in it dies.** Each member of the cast says in `lost` where the story goes then.

A mistake in a step's name, a cast member's name or a `{NAME}` in the text is reported at start-up.

## Big events

A big event is a story that changes the whole region. It has `<scale>Region</scale>`, and only one runs at a time. This one ends with wreckage outside a port, unless the player pays to have it cleared:

```xml
<li>
  <id>breaks</id>
  <after>0.5~1</after>
  <speaker>nobody</speaker>
  <text>The barge near {PORT} has broken up. Ships that cross the wreckage may lose a drive to it.</text>
  <does>
    <li Class="HardBurn.StoryDo_Condition"><kind>Debris</kind><at>PORT</at><days>6~8</days><radius>1.5</radius></li>
    <li Class="HardBurn.StoryDo_Region"><force>Trade</force><by>-0.08</by><why>HBX_Barge</why><about>PORT</about></li>
  </does>
  <end>true</end>
</li>
```

The whole of it is in [`BigEvent.xml`](examples/HardBurnExample/1.7/Defs/BigEvent.xml).

| Effect | What it does |
|---|---|
| `StoryDo_Region` | Moves `Pirates`, `Patrols` or `Trade` by `by`. `why` is the end of a key in your language file, here `HB_Region_Why_HBX_Barge`, and {0} in that text is the member of the cast named in `about`. |
| `StoryDo_Condition` | Starts a condition at a station, or ends it with `<ends>true</ends>`: `Strike`, `Blockade`, `Quarantine`, `Sinking` or `Debris`. The other kinds need code that sets them up. `days` is how long it lasts. |

Give the player a warning and something to do about it before anything happens, and make sure it ends by itself. A condition with no `days` lasts until something ends it.

**What goes wrong.** A `why` with no text is reported at start-up. If your event never comes, another one may be running or may have ended too recently: *Stories: list running, and why the others aren't* says so.

## Sounds

A sound is RimWorld's own `SoundDef`. This one is the gun's, and it borrows Hard Burn's clips at a higher pitch:

```xml
<SoundDef>
  <defName>HBX_Shot_LightCannon</defName>
  <context>MapOnly</context>
  <maxSimultaneous>3</maxSimultaneous>
  <subSounds>
    <li>
      <grains>
        <li Class="AudioGrain_Folder">
          <clipFolderPath>HB/RailgunShot</clipFolderPath>
        </li>
      </grains>
      <volumeRange>40~45</volumeRange>
      <pitchRange>1.15~1.25</pitchRange>
    </li>
  </subSounds>
</SoundDef>
```

Your own clips go in a `Sounds` folder in your mod, and the path is from there.

How a station sounds is an `HB_StationSoundDef`. Each figure is beside an ordinary station's 1.

```xml
<HardBurn.HB_StationSoundDef>
  <defName>HBX_StationSound_Chandlery</defName>
  <station>HBX_StationKind_Chandlery</station>
  <hum>0.7</hum>
  <voices>1.2</voices>
  <tools>0.5</tools>
</HardBurn.HB_StationSoundDef>
```

`hum` is the station's machinery, `pitch` its note, `voices` people talking and `tools` work going on. A station without one sounds like an ordinary one.

**Trying it.** *Sounds: play one...* and *Sounds: print what's heard*.

**What goes wrong.** If the folder has no clips in it, the log says so at start-up. A sound for the map (`MapOnly`) is silent on the world map.

## With C#

Refer to `HardBurn.dll` and `HardBurn.Core.dll` in Hard Burn's `1.7/Assemblies`, and don't ship copies of them. [The example's project file](examples/HardBurnExampleCode/Source/HardBurnExampleCode.csproj) has everything set up: change the two paths and run `dotnet build -c Release`.

Only what's named on this page is meant to stay the same between versions. The rest can change with any update.

**A need for stories.** Return null if it's met. Otherwise return the reason, which the player reads on the greyed-out choice.

```csharp
public class StoryNeed_Meals : HB_StoryNeed
{
    public int count = 10;

    // Null if it's met. Otherwise the reason, which the player reads on the greyed-out choice.
    public override string WhyNot(HB_StoryRun run, Map map)
        => Aboard(map) >= count ? null : "HBXC_TooFewMeals".Translate(count).ToString();
```

**An effect.** Derive from `HB_StoryDo` and override `Do`. In the XML it's `<li Class="YourNamespace.YourClass">` with your public fields inside. Both have a `ConfigErrors(HB_StoryDef def)` for reporting mistakes at start-up. `run.Member("ID")` gives you one of the cast.

**An event that stories can start on.** Make an `HB_StoryEventDef` and call this when it happens, with whichever ship, station or person it's about:

```csharp
Stories.Happened(EventDefOf.HBXC_On_NewQuadrum);
```

It's safe to call from anywhere. Nothing is shown to the player before your own code has finished.

| Also useful | What it does |
|---|---|
| `Region.Push(force, by, why, about)` | The same as `StoryDo_Region` |
| `Contacts.Actions(contact)` | The orders a player can give about a ship or station |
| `GameComponent_HBContacts.Instance.contacts` | What's on the sensors |
| `GameComponent_HBEngagement.Instance` | The fight, if there is one. `Active` says so. |
| `Stations.SpawnPlace(map, stationDef, out place)` | Puts a station on the orbit map |
| `Refits.Apply(thing, refitDef)` | Refits one part |

**What goes wrong.** A class the game can't find is reported as `Could not find type named`. Check the namespace and that your DLL is in `1.7/Assemblies`. If your code throws an error inside a story, that effect is skipped, the error goes in the log and the story carries on.
