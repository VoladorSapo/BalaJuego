using UnityEngine;

public class LinearProyectileMovement :AAngleProyectileMovement{

    protected override void Move()
    {
        GetComponent<Rigidbody2D>().linearVelocity = transform.rotation * Vector2.left * speed * timeMagnitude;
        //transform.Translate(Vector2.left * speed * Time.deltaTime * timeMagnitude);
        //transform.position = new Vector3(transform.position.x, transform.position.y, z);
    }
    }
