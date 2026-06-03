using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class s_ChangeDesk : MonoBehaviour

    {   
    void Update()
    {
        //Vector2 _actVel = new Vector2(0,0);
        //if(Input.GetKey(KeyCode.UpArrow))
        //{
        //    _actVel = new Vector2(_actVel.x -1,0);
        //}
        //if(Input.GetKey(KeyCode.DownArrow))
        //{
        //    _actVel = new Vector2(_actVel.x +1,0);
        //}
        //if(Input.GetKey(KeyCode.LeftArrow))
        //{
        //    _actVel = new Vector2(_actVel.x, _actVel.y -1);
        //}
        //if(Input.GetKey(KeyCode.RightArrow))
        //{
        //    _actVel = new Vector2(_actVel.x, _actVel.y + 1);
        //}
        //_actVel *= Time.deltaTime;

        //transform.localScale = new Vector3(transform.localScale.x + _actVel.y, transform.localScale.y + _actVel.y, transform.localScale.z + _actVel.x);



        //Vector2 _actTrans = new Vector2(0, 0);
        //if (Input.GetKey(KeyCode.W))
        //{
        //    _actTrans = new Vector2(_actTrans.x - 1, 0);
        //}
        //if (Input.GetKey(KeyCode.S))
        //{
        //    _actTrans = new Vector2(_actTrans.x + 1, 0);
        //}
        //if (Input.GetKey(KeyCode.A))
        //{
        //    _actTrans = new Vector2(_actTrans.x, _actTrans.y - 1);
        //}
        //if (Input.GetKey(KeyCode.D))
        //{
        //    _actTrans = new Vector2(_actTrans.x, _actTrans.y + 1);
        //}
        //_actTrans *= Time.deltaTime * .1f;

        //transform.localPosition = new Vector3(transform.localPosition.x + _actTrans.x, transform.localPosition.y, transform.localPosition.z + _actTrans.y);
    }

    private void Start()
    {
        float height = AllManager.man.Config().DeskHeight * .01f + .05f ;
        // transform.position = new Vector3(transform.position.x, height, transform.position.z);
    }
}
