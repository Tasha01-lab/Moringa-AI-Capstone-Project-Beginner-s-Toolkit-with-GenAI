using Godot;
using System;

public partial class Player : Sprite2D 
{
    [Export] 
    public float Speed = 400f;

    public override void _Ready()
    {
        GD.Print("Setup Successful! VS Code and Godot are linked.");
    }

    public override void _Process(double delta)
    {
        Vector2 velocity = Vector2.Zero;

        if (Input.IsActionPressed("ui_right")) velocity.X += 1;
        if (Input.IsActionPressed("ui_left"))  velocity.X -= 1;
        if (Input.IsActionPressed("ui_down"))  velocity.Y += 1;
        if (Input.IsActionPressed("ui_up"))    velocity.Y -= 1;

        // Move the icon based on input and time (delta)
        Position += velocity.Normalized() * Speed * (float)delta;
    }
}