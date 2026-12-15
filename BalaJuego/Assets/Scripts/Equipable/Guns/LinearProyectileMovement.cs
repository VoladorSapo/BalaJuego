using UnityEngine;

public class LinearProyectileMovement : AAngleProyectileMovement {
    Rigidbody2D rb2d;


    protected override void Move() {
        rb2d.linearVelocity = transform.rotation * Vector2.left * speed * timeMagnitude;
        //transform.Translate(Vector2.left * speed * Time.deltaTime * timeMagnitude);
        //transform.position = new Vector3(transform.position.x, transform.position.y, z);
    }
    public override void DeactivateMovement() {
        base.DeactivateMovement();
        rb2d.linearVelocity = Vector2.zero;
    }
    protected override void Start() {
        base.Start();
        rb2d = GetComponent<Rigidbody2D>();
    }
}
