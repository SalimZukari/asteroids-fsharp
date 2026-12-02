module Asteroids
open System

type coordinate = float * float
type windowSize = float * float
type unitVector = float * float

let direction (angle: float) : unitVector =
        let newX = 1.0 * cos(-angle*Math.PI/180.0) - 0.0 * sin(-angle*Math.PI/180.0)
        let newY = 1.0 * sin(-angle*Math.PI/180.0) + 0.0 * cos(-angle*Math.PI/180.0)
        newX, newY

let newRandom = System.Random ()


type gameObject (pos: coordinate, rad: float, vel: float, uV: unitVector) =
    let mutable _position = pos
    let mutable _unitVector = uV
    let mutable _radius = rad
    let mutable _velocity = vel

//Properties
    static member deltaTime = 50.0

    member this.Velocity
        with get () = _velocity
        and set (value) = _velocity <- value

    member this.unitVector
        with get () = _unitVector
        and set (value) = _unitVector <- value
    
    member this.Position
        with get() = _position
        and set (value) = _position <- value

    member val Radius = _radius with get, set

//Methods
    member this.direction (angle: float) =
        let x = fst this.unitVector
        let y = snd this.unitVector
        let newX = 
            x * cos(angle*Math.PI/180.0) - y * sin(angle*Math.PI/180.0)
        let newY = 
            x * sin(angle*Math.PI/180.0) + y * cos(angle*Math.PI/180.0)
        let newUnitVector = newX, newY
        _unitVector <- newUnitVector

    member this.updatePosition =
        let fstNewPos = 
            fst _position + 
                (gameObject.deltaTime/1000.0) * this.Velocity
                    * (fst (this.unitVector))
        let sndNewPos = 
            snd _position + 
                (gameObject.deltaTime/1000.0) * this.Velocity
                    * (snd (this.unitVector))
        if (fst _position) < 0 then
            _position <- 512.0, (snd _position)
        else if (fst _position) > 512 then
            _position <- 0.0, (snd _position)
        else if (snd _position) < 0 then
            _position <- (fst _position), 512.0
        else if (snd _position) > 512 then
            _position <- (fst _position), 0.0
        else
            _position <- fstNewPos, sndNewPos

    member this.Intersect (other: gameObject) =
        let distance = Math.Sqrt(((fst this.Position) - (fst other.Position)) ** 2.0 
            + ((snd this.Position) - (snd other.Position)) ** 2.0)
        distance <= ((this.Radius) + (other.Radius))


type asteroid (pos: coordinate, rad: float, vel: float, uV: unitVector, isDestroyed: bool, counter: int, canCollide: bool) =
    inherit gameObject(pos, rad, vel, uV)

    let mutable _isDestroyed = isDestroyed
    let mutable _counter = counter
    let mutable _canCollide = canCollide

//Properties
    member this.AsteroidCounter
        with get () = _counter
        and set (value) = _counter <- value

    member this.CanCollide 
            with get() = _canCollide
            and set (value) = _canCollide <- value

    member this.IsDestroyed 
        with get() = _isDestroyed
        and set (value) = _isDestroyed <- value

//Methods
    member this.Update () =
        if this.AsteroidCounter > 0 then
            this.AsteroidCounter <- this.AsteroidCounter - 1
        else
            this.CanCollide <- true

    member this.Split () =
        if this.Radius <= 8.0 then
            _isDestroyed <- true
            []
        else
            let newDir = float (newRandom.Next(1, 360))
            let newPos1 = 
                (fst this.Position) + (this.Radius/2.0),
                    (snd this.Position) - (this.Radius/2.0)
            let newPos2 = 
                (fst this.Position) - (this.Radius/2.0),
                    (snd this.Position) + (this.Radius/2.0)
            _isDestroyed <- true
            [
            asteroid(newPos1, this.Radius/2.0, 
                this.Velocity, direction (float -newDir), 
                false, 70, false) ;
            asteroid(newPos2, this.Radius/2.0, 
                this.Velocity, direction (float newDir), 
                false, 70, false)
            ]
    
    static member checkSpawn (a: asteroid) (aL: asteroid list) =
        for i in aL do
            if i.Intersect a then
                a.IsDestroyed <- true
        if a.IsDestroyed = true then
            asteroid(
            (float (newRandom.Next(0, 512)), 
                float (newRandom.Next(0, 512))), 
            32.0, 10.0, (direction (newRandom.Next(1, 360))), 
            false, 0, true)
        else
            a


type spaceship (pos: coordinate, rad: float, vel: float, uV: unitVector) =
    inherit gameObject(pos, rad, vel, uV)

//Property
    member this.accelerate () =  
        let newVelocity = min (20.0) (this.Velocity + (gameObject.deltaTime/1000.0) * 20.0)
        this.Velocity <- newVelocity 

//Methods
    member this.checkForSpaceshipSpawn (s1: spaceship) (aLst: asteroid list) : spaceship = 
        let mutable testShip = s1
        for i in aLst do
            while i.Intersect testShip do
                let newShip = spaceship(
                    ((float (newRandom.Next(0, 512)), 
                    float (newRandom.Next(0, 512))), 8.0, 0.0, 
                    direction (newRandom.Next(1, 360))))
                testShip <- newShip
        testShip

    member this.leftArrow () =
        this.unitVector <- direction 10.0

    member this.rightArrow () =
        this.unitVector <- direction -10.0


type bullet (pos: coordinate, rad: float, vel: float, uV: unitVector, isDestroyed: bool, counter: float) =
    inherit gameObject(pos, rad, vel, uV)

    let mutable _isDestroyed = isDestroyed
    let mutable _counter = counter

//Properties
    member this.Counter
        with get () = _counter
        and set (value) = _counter <- value

    member this.IsDestroyed 
        with get() = _isDestroyed
        and set (value) = _isDestroyed <- value

//Method
    member this.CountDown =
        if this.Counter <= 0.0 then
            this.IsDestroyed <- true
        else
            this.Counter <- this.Counter - (gameObject.deltaTime/1000.0)


type game (rockList: asteroid list, shootingList: bullet list, ship: spaceship) =
    let mutable _bulletList = shootingList
    let mutable _asteroidList = rockList

//Properties
    member this.Ship 
        with get () = ship
    
    member this.AsteroidList 
        with get () = _asteroidList
        and set (value) = _asteroidList <- value

    member this.BulletList 
        with get () = _bulletList
        and set (value) = _bulletList <- value

//Methods
    member this.BulletAsteroidCollisions (b: bullet list) (a: asteroid list) =
        for i in b do
            for j in a do
                if i.Intersect j then
                    i.IsDestroyed <- true
                    j.IsDestroyed <- true

    member this.AsteroidCollisions (a: asteroid list) =
        let checkForTheSame (c: asteroid) (d: asteroid) =
            if c = d then
                true
            else false
        for i in a do
            for j in a do
                if i.Intersect j && not(checkForTheSame i j) 
                    && i.CanCollide = true then
                        i.IsDestroyed <- true
                        j.IsDestroyed <- true

    member this.update () =
        //Bullets disappear after two seconds
        this.BulletList |> List.map (fun i -> i.CountDown) |> ignore

        //Update asteroid positions
        this.AsteroidList |> List.map (fun i -> i.updatePosition) |> ignore

        //Update bullet positions
        this.BulletList |> List.map (fun i -> i.updatePosition) |> ignore

        //Update spaceship position
        ship.updatePosition

        //Check for asteroids shot
        this.BulletAsteroidCollisions this.BulletList this.AsteroidList

        //Check for asteroid collisions
        this.AsteroidCollisions this.AsteroidList

        //Asteroids don't immediately collide after collide with each other
        this.AsteroidList |> List.map (fun i -> i.Update ()) |> ignore

        //Split collision asteroids
        this.AsteroidList |> List.map (fun i ->
            if i.IsDestroyed = true then
                this.AsteroidList <- i.Split () @ this.AsteroidList) |> ignore

        //Check for bullets destroyed
        this.BulletList <- this.BulletList |> List.filter (fun i -> i.IsDestroyed = false)

        //Check for asteroids that are destroyed
        this.AsteroidList <- this.AsteroidList |> List.filter (fun i -> i.IsDestroyed = false)

//Assert klassen har ingen properties
type Assert () =
//Method
    static member test (str: string) (a: 'a) (b: 'b) (f: 'a -> 'b -> bool) : unit =
        let result = f a b
        if result then
            printfn "Pass: %s" str
        else
            printfn "Fail: %s" str