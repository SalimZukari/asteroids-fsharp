module Asteroids


type coordinate = float * float
type windowSize = float * float
type unitVector = float * float

/// <summary>
/// Calculates a unit vector based on the given angle.
/// </summary>
/// <param name="angle">The angle in degrees.</param>
/// <returns>A unit vector.</returns>
val direction : float -> unitVector

/// <summary>
/// Represents a game object with position, radius, velocity, and unit vector.
/// </summary>
type gameObject =
    new : coordinate * float * float * unitVector -> gameObject
    static member deltaTime : float
    /// <summary>
    /// Gets or sets the velocity of the game object.
    /// </summary>
    /// <returns>The velocity of the game object.</returns>
    member Velocity : float with get, set
    /// <summary>
    /// Gets or sets the unit vector of the game object.
    /// </summary>
    /// <returns>The unit vector of the game object.</returns>
    member unitVector : unitVector with get, set
    /// <summary>
    /// Gets or sets the position of the game object.
    /// </summary>
    /// <returns>The position of the game object.</returns>
    member Position : coordinate with get, set
    /// <summary>
    /// Gets or sets the radius of the game object.
    /// </summary>
    /// <returns>The radius of the game object.</returns>
    member Radius : float with get, set
    /// <summary>
    /// Changes the direction of the game object based on the given angle.
    /// </summary>
    /// <param name="angle">The angle in degrees.</param>
    member direction : float -> unit
    /// <summary>
    /// Updates the position of the game object based on its velocity and unit vector.
    /// </summary>
    member updatePosition : unit
    /// <summary>
    /// Checks if the game object intersects with another game object.
    /// </summary>
    /// <param name="other">The other game object to check for intersection.</param>
    /// <returns>True if the game objects intersect; otherwise, false.</returns>
    member Intersect : gameObject -> bool
    
/// <summary>
/// Represents an asteroid with position, radius, velocity, unit vector, and destruction status.
/// </summary>
type asteroid =
    inherit gameObject
    new : coordinate * float * float * unitVector * bool * int * bool -> asteroid
    /// <summary>
    /// Gets or sets a value indicating whether the asteroid is destroyed.
    /// </summary>
    /// <returns>True if the asteroid is destroyed; otherwise, false.</returns>
    member IsDestroyed : bool

    /// <summary>
    /// Splits the asteroid into smaller asteroids.
    /// </summary>
    /// <returns>A list of smaller asteroids.</returns>
    member Split : unit -> asteroid list

    static member checkSpawn : asteroid -> asteroid list -> asteroid
    
/// <summary>
/// Represents a spaceship with position, radius, velocity, and unit vector.
/// </summary>
type spaceship =
    inherit gameObject
    new : coordinate * float * float * unitVector -> spaceship
    /// <summary>
    /// Increases the velocity of the spaceship up to a maximum value.
    /// </summary>
    member accelerate : unit -> unit
    /// <summary>
    /// Checks for spaceship spawn, avoiding overlaps with asteroids.
    /// </summary>
    /// <param name="s1">The spaceship to check for spawn.</param>
    /// <param name="aLst">The list of asteroids to avoid overlaps.</param>
    /// <returns>The spawned spaceship.</returns>
    member checkForSpaceshipSpawn : spaceship -> asteroid list -> spaceship
    /// <summary>
    /// Turns the spaceship left by adjusting its unit vector.
    /// </summary>
    member leftArrow : unit -> unit
    /// <summary>
    /// Turns the spaceship right by adjusting its unit vector.
    /// </summary>
    member rightArrow : unit -> unit

/// <summary>
/// Represents a bullet with position, radius, velocity, unit vector, and destruction status.
/// </summary>
type bullet =
    inherit gameObject
    new : coordinate * float * float * unitVector * bool * float -> bullet
    /// <summary>
    /// Gets or sets the counter value.
    /// </summary>
    /// <returns>The counter value.</returns>
    member Counter : float
    /// <summary>
    /// Updates the bullet, decreasing the counter and marking as destroyed when the counter reaches zero.
    /// </summary>
    /// <returns>Unit.</returns>
    member CountDown : unit
    /// <summary>
    /// Gets or sets a value indicating whether the bullet is destroyed.
    /// </summary>
    /// <returns>True if the bullet is destroyed; otherwise, false.</returns>
    member IsDestroyed : bool

/// <summary>
/// Represents the game state with a user, a list of asteroids, a list of bullets, and a spaceship.
/// </summary>
type game =
    new : asteroid list * bullet list * spaceship -> game
    /// <summary>
    /// Gets the spaceship.
    /// </summary>
    /// <returns>The spaceship.</returns>
    member Ship : spaceship
    /// <summary>
    /// Gets or sets the list of asteroids.
    /// </summary>
    /// <returns>The list of asteroids.</returns>
    member AsteroidList : asteroid list with get, set
    /// <summary>
    /// Gets or sets the list of bullets.
    /// </summary>
    /// <returns>The list of bullets.</returns>
    member BulletList : bullet list with get, set
    /// <summary>
    /// Checks for collisions between bullets and asteroids, updating the asteroid list accordingly.
    /// </summary>
    /// <param name="b">The list of bullets.</param>
    /// <param name="a">The list of asteroids.</param>
    member BulletAsteroidCollisions : b:bullet list -> a:asteroid list -> unit
    /// <summary>
    /// Checks for collisions between asteroids, updating the asteroid list accordingly.
    /// </summary>
    /// <param name="a">The list of asteroids.</param>
    member AsteroidCollisions : a:asteroid list -> unit
    /// <summary>
    /// Updates the game state, including asteroid positions, bullet positions, spaceship position, and collision checks.
    /// </summary>
    member update : unit -> unit

/// <summary> A class to run tests with </summary>
/// <return> A class that tests </return>
type Assert =
    new : unit -> Assert
    // <summary> Compares two arguments </summary>
    /// <param name="str"> A string explaining test </param>
    /// <param name="a"> The first element </param>
    /// <param name="b"> The second element </param>
    /// <param name="f"> A function that takes a & b and compares them </param>
    /// <return> Pass if the test passes, and Fail otherwise </return>
    static member test : string -> 'a -> 'b -> ('a -> 'b -> bool) -> unit 


