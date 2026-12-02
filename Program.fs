// DIKU.Canvas comes from the NuGet reference in Asteroids.fsproj
open Canvas
open Color
open Asteroids

type state = game

let newRandom = System.Random ()
let w = 512

let mutable asteroidList : asteroid list = []

for i in [1..4] do
    let newAsteroid : asteroid = 
        asteroid(
            (float (newRandom.Next(0, 512)), 
                float (newRandom.Next(0, 512))), 
            32.0, 10.0, (direction (newRandom.Next(1, 360))), 
            false, 0, true)
    asteroidList <- (asteroid.checkSpawn newAsteroid asteroidList)::asteroidList
    


let mutable shipOrientation = float (newRandom.Next(1, 360))
let rocketShip = 
    let rocket = 
        spaceship(
            (float (newRandom.Next(0, 512)), float (newRandom.Next(0, 512))), 
            8.0, 0.0, (direction (shipOrientation)))
    rocket.checkForSpaceshipSpawn rocket asteroidList

let mutable bulletList: bullet list = []

let bulletsToGraphic (bullList: bullet list) =
    bullList |> List.map (fun i -> 
        filledEllipse green i.Radius i.Radius 
        |> translate (fst i.Position) (snd i.Position))

let asteroidsToGraphic (rockList: asteroid list) = 
    rockList |> List.map (fun i -> 
        if i.IsDestroyed = true then
            emptyTree
        else
            filledEllipse orange i.Radius i.Radius 
            |> translate (fst i.Position) (snd i.Position))

let rec listsToGraphic (aList: PrimitiveTree list) =
    match aList with
        head::tail ->
            onto (head) (listsToGraphic tail)
        | _ ->
            emptyTree

let background = filledRectangle black (float w) (float w) 

let rocketGraphic (rocket: spaceship) =
    let trianglePoints = 
        [(fst rocket.Position + rocket.Radius, snd rocket.Position);
            (fst rocket.Position - rocket.Radius, snd rocket.Position - 7.0);
            (fst rocket.Position - rocket.Radius, snd rocket.Position + 7.0)]
    filledPolygon white trianglePoints 
    |> rotate (fst rocket.Position) (snd rocket.Position)
        (-shipOrientation*System.Math.PI/180.0)

let bulletGraphic (shot: bullet) =
    filledEllipse green shot.Radius shot.Radius
    |> translate (fst shot.Position) (snd shot.Position)

let testBox =  
    filledRectangle red 50.0 50.0
    |> translate   200.0 200.0
    |> rotate 0.0 0.0 (25.0*System.Math.PI/180.0)      

let gameScreen (r: spaceship) (a: asteroid list) (b: bullet list) : PrimitiveTree =
    let asteroidsOnScreen = 
        asteroidsToGraphic a
    let bulletsOnScreen =
        bulletsToGraphic b
    onto (rocketGraphic r) 
        (onto (listsToGraphic asteroidsOnScreen) 
            (onto (listsToGraphic bulletsOnScreen) (background)))


let theGame = game(asteroidList, bulletList, rocketShip)

let draw (s: state) = make (gameScreen s.Ship s.AsteroidList s.BulletList)

let react (s:state) (ev:Event) : state option =
    let collisionDetected = 
        theGame.AsteroidList 
        |> List.exists (fun asteroid -> theGame.Ship.Intersect(asteroid))
    let gameWon = theGame.AsteroidList |> List.isEmpty
    match ev with
        | _ when collisionDetected ->
            None
        | _ when gameWon ->
            None
        | Event.TimerTick ->
            s.update ()
            Some s
        | LeftArrow -> 
            s.Ship.direction -10.0 
            shipOrientation <- shipOrientation + 10.0
            Some s
        | RightArrow ->
            s.Ship.direction 10.0
            shipOrientation <- shipOrientation - 10.0
            Some s
        | UpArrow -> 
            s.Ship.accelerate ()
            Some s
        | Key ' ' ->
            let theBullet = bullet(
                s.Ship.Position, 2.0, 160.0, s.Ship.unitVector, false, 2.0
                )
            s.BulletList <- s.BulletList @ [theBullet]
            Some s
        | _ ->
            None


let delayTime = Some (int gameObject.deltaTime)
let initialState = theGame

interact "Asteroids" w w delayTime draw react initialState

//Tests

// Test asteroid creation and spawn check
let mutable asteroidlst : asteroid list = []
for i in [1..4] do
    let asteroids = 
        asteroid(
            (float (newRandom.Next(0, 512)), 
                float (newRandom.Next(0, 512))), 
            32.0, 10.0, (direction (newRandom.Next(1, 360))), 
            false, 0, true)
    asteroidlst <- (asteroid.checkSpawn asteroids asteroidlst)::asteroidlst

Assert.test "Asteroids don't intersect immediately after spawn" 
    (asteroidlst.[0].IsDestroyed) false (=)

// Other asteroid-related tests go here



// Test spaceship creation and interactions
let dir = direction 10.0
let asteroid1 = new asteroid ((0.0, 0.0), 32.0, 10.0, dir, false, 0, true)
let ship = new spaceship ((0.0,0.0), 8.0, 0.0, dir)

let mutable shipOri = float (newRandom.Next(1, 360))

Assert.test "Intersection causes the intersecting objects to be destroyed" 
    (asteroid1.Intersect ship) true (=)





// Test bullet creation, movement, and destruction
let mutable bulletLst: bullet list = []

let dir4 = direction 0
let rocket4 = 
    new spaceship(
        (float (newRandom.Next(0, 512)), float (newRandom.Next(0, 512))), 
        8.0, 0.0, dir4)

let bullet1 = new bullet (rocket4.Position, 2.0, 160.0, rocket4.unitVector, false, 2.0)
bulletLst <- bulletLst @ [bullet1]

for i = 1 to 100 do
    bullet1.updatePosition
    bullet1.CountDown
    printfn "%A" bullet1.Position

List.filter (fun bullet -> (bullet:bullet).IsDestroyed = false) bulletLst |> List.length |> printfn "%A"

Assert.test "Bullet destroyed" (bullet1.IsDestroyed) true (=)

let bullet2 = new bullet ((0.0, 0.0), 2.0, 10.0, direction 0.0, false, 2.0)
bullet2.CountDown
Assert.test "Test bullet countdown" bullet2.IsDestroyed false (=)



// Test direction function and unit vectors
let dir10=  direction 45.0
let spaceship10 = spaceship((0.0, 0.0), 10.0, 0.0, (dir10))

let unitVectorInt = System.Math.Round (fst spaceship10.unitVector, 1), System.Math.Round (snd spaceship10.unitVector, 1)
Assert.test "Test direction function" (unitVectorInt) (0.7, 0.7) (=)





// Test spaceship movement methods
let spaceship1 = spaceship((0.0, 0.0), 10.0, 0.0, (1.0, 0.0))
for i=1 to 20 do
    spaceship1.accelerate()
Assert.test "Test spaceship accelerate method" spaceship1.Velocity 20.0 (=)

let spaceship2 = spaceship((0.0, 0.0), 10.0, 0.0, (1.0, 0.0))
spaceship2.leftArrow()
Assert.test "Test spaceship leftArrow method" spaceship2.unitVector (0.984807753012208, 0.17364817766693033) (=)

let spaceship3 = spaceship((0.0, 0.0), 10.0, 0.0, (1.0, 0.0))
spaceship3.rightArrow()
Assert.test "Test spaceship rightArrow method" spaceship3.unitVector (0.984807753012208, -0.17364817766693033) (=)





// Test asteroid splitting functionality
let asteroid10 = asteroid((0.0, 0.0), 16.0, 10.0, (1.0, 0.0), false, 0, true)
let splitAsteroids = asteroid10.Split()
Assert.test "Test asteroid Split method" (List.length splitAsteroids) 2 (=)




// Test game update functionality
let asteroidList4 = [asteroid((0.0, 0.0), 8.0, 10.0, (1.0, 0.0), false, 0, true);asteroid((0.0, 0.0), 16.0, 10.0, (1.0, 0.0), false, 0, true)]
let bulletList4 = [bullet((0.0, 0.0), 2.0, 10.0, (1.0, 0.0), false, 2.0)]
let spaceship4 = spaceship((0.0, 0.0), 10.0, 0.0, (1.0, 0.0))
let game1 = game(asteroidList4, bulletList4, spaceship4)
game1.update()
Assert.test "Test game update method" (List.length game1.AsteroidList) 2 (=)