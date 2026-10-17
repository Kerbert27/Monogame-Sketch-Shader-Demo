

using Microsoft.Xna.Framework;

namespace SimpleEngine {
    public class Particle {
        public Vector3 Position { get; set; }
        public Vector3 Velocity { get; set; }
        public Vector3 Acceleration { get; set; }
        public float Age { get; set; }
        public float MaxAge { get; set; }
        public Vector3 Color { get; set; }
        public float Size { get; set; }
        public float SizeVelocity { get; set; }
        public float SizeAcceleration { get; set; }
        public Vector3 collider { get; set; }
        public bool enableCollision { get; set; }
        public float friction { get; set; }
        public Particle() { 
            Age = -1;
            enableCollision = false;
        }
        public bool Update(float ElapsedGameTime) {
            if (Age < 0) return false;
            Velocity += Acceleration * ElapsedGameTime;
            Position += Velocity * ElapsedGameTime;
            SizeVelocity += SizeAcceleration * ElapsedGameTime;
            Size += SizeVelocity * ElapsedGameTime;
            Age += ElapsedGameTime;
            if (Age > MaxAge) {
                Age = -1;
                return false;
            }
            if(enableCollision && Position.Y <= collider.Y) {
                Velocity = friction * new Vector3(Velocity.X, -Velocity.Y, Velocity.Z);
            }
            return true;
        }
        public bool IsActive() { return Age < 0 ? false : true; }
        public void Activate() { Age = 0; }
        public void Init() {
            Age = 0; Size = 1; SizeVelocity = SizeAcceleration = 0;
        }
    }
}
