//========= Copyright 2018, HTC Corporation. All rights reserved. ===========
using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UIElements;

namespace ViveSR
{
    namespace anipal
    {
        namespace Eye
        {
            public class s_SaveEyeTracking : MonoBehaviour
            {
                internal class MonoPInvokeCallbackAttribute : Attribute
                {
                    public MonoPInvokeCallbackAttribute() { }
                }

                public int LengthOfRay = 25;
                [SerializeField] private LineRenderer GazeRayRendererLeft;
                [SerializeField] private LineRenderer GazeRayRendererRight;
                [SerializeField] private LineRenderer GazeRayRendererCombined;

                [SerializeField] private GameObject DebugTextPos;
                [SerializeField] private GameObject LeftPos;
                [SerializeField] private GameObject RightPos;
                [SerializeField] private TMP_Text DebugText;
                
                [SerializeField] private bool LeftRayShow;
                [SerializeField] private bool RightRayShow;
                [SerializeField] private bool CombinedRayShow;
                private static EyeData_v2 eyeData_l = new EyeData_v2();
                private static EyeData_v2 eyeData_r = new EyeData_v2();
                private static EyeData_v2 eyeData_c = new EyeData_v2();
                private bool eye_callback_registered = false;

                private bool _was_click = false;
                public void ThereWasAClick () { 
                    _was_click = true; 
                    StartCoroutine (ClickReset ());
                }
                IEnumerator ClickReset () {
                    yield return new WaitForEndOfFrame ();
                    _was_click = false;
                }


                s_VSearchControl _vsearch;
                s_RoomController _roomController;
                [SerializeField] string savePath = "/SaveData/EyeTracking/";
                string _fileLoc;
                string _vpNum;

                bool _started = true;

                private void Start()
                {
                    _vsearch = s_VSearchControl.con;
                    _roomController = s_RoomController.room;
                    _vpNum = AllManager.man.Config().VP_Nummer;
                    createInitSaveDir();
                    Assert.IsNotNull(GazeRayRendererLeft);

                    if (!SRanipal_Eye_Framework.Instance.EnableEye)
                    {
                        enabled = false;
                        return;
                    }

                    if (!LeftRayShow) { GazeRayRendererLeft.gameObject.SetActive(false); }
                    if(!RightRayShow) { GazeRayRendererRight.gameObject.SetActive(false); }
                    if (!CombinedRayShow) { GazeRayRendererCombined.gameObject.SetActive(false); }
                    
          //          StartCoroutine(DelayedStart());
                }

                //IEnumerator DelayedStart()
                //{
                //    yield return new WaitForSeconds(1.2f);
                //    _started = true;

                //    if (!SRanipal_Eye_Framework.Instance.EnableEye)
                //    {
                //        enabled = false;
                //    }
                //}


            void createInitSaveDir()
                {
                    _fileLoc = Application.streamingAssetsPath + savePath + AllManager.man.Config().VP_Nummer + ".csv";
                    Debug.Log(_fileLoc + " loc  _ " + " file name");

                    if (!Directory.Exists(_fileLoc))
                    {
                        Directory.CreateDirectory(Application.streamingAssetsPath + savePath);
                        Debug.Log("Created Dir");
                    }
                    else
                    {
                        Debug.Log("Directory existed");
                    }
                    File.WriteAllText(_fileLoc, "VP_Nummer; Block; Trial;game_time_in_sec;time; x_left; y_left; x_right; y_right; fov_combined; ray_length_combined; was_click");
                }

                public static Vector3 ComputeAverage(Vector3 vector1, Vector3 vector2)
                {
                    // Addiere die entsprechenden Komponenten der Vektoren
                    float averageX = (vector1.x + vector2.x) / 2f;
                    float averageY = (vector1.y + vector2.y) / 2f;
                    float averageZ = (vector1.z + vector2.z) / 2f;

                    // Erstelle und gib den durchschnittlichen Vektor zurück
                    return new Vector3(averageX, averageY, averageZ);
                }

                private void Update()
                //private void FixedUpdate()
                {
                    if (_started)
                    {
                        if (SRanipal_Eye_Framework.Status != SRanipal_Eye_Framework.FrameworkStatus.WORKING &&
                            SRanipal_Eye_Framework.Status != SRanipal_Eye_Framework.FrameworkStatus.NOT_SUPPORT) return;

                        if (SRanipal_Eye_Framework.Instance.EnableEyeDataCallback == true && eye_callback_registered == false)
                        {
                            SRanipal_Eye_v2.WrapperRegisterEyeDataCallback(Marshal.GetFunctionPointerForDelegate((SRanipal_Eye_v2.CallbackBasic)EyeCallback));
                            eye_callback_registered = true;
                        }
                        else if (SRanipal_Eye_Framework.Instance.EnableEyeDataCallback == false && eye_callback_registered == true)
                        {
                            SRanipal_Eye_v2.WrapperUnRegisterEyeDataCallback(Marshal.GetFunctionPointerForDelegate((SRanipal_Eye_v2.CallbackBasic)EyeCallback));
                            eye_callback_registered = false;
                        }

                        Vector3 GazeOriginLeftLocal, GazeDirectionLeftLocal;
                        Vector3 GazeOriginRightLocal, GazeDirectionRightLocal;
                        Vector3 GazeOriginCombinedLocal, GazeDirectionCombinedLocal;

                        if (eye_callback_registered)
                        {
                            if (SRanipal_Eye_v2.GetGazeRay(GazeIndex.LEFT, out GazeOriginLeftLocal, out GazeDirectionLeftLocal, eyeData_l)) { }
                            else { Debug.LogWarning("NoLeftEyeInfo"); }

                            if (SRanipal_Eye_v2.GetGazeRay(GazeIndex.RIGHT, out GazeOriginRightLocal, out GazeDirectionRightLocal, eyeData_r)) { }
                            else { Debug.LogWarning("NoRightEyeInfo"); }

                            if (SRanipal_Eye_v2.GetGazeRay(GazeIndex.COMBINE, out GazeOriginCombinedLocal, out GazeDirectionCombinedLocal, eyeData_c)) { }
                            else { Debug.LogWarning("NoCombinedEyeInfo"); }
                        }
                        else
                        {
                            if (SRanipal_Eye_v2.GetGazeRay(GazeIndex.LEFT, out GazeOriginLeftLocal, out GazeDirectionLeftLocal)) { }
                            else { Debug.LogWarning("NoLeftEyeInfo"); }

                            if (SRanipal_Eye_v2.GetGazeRay(GazeIndex.RIGHT, out GazeOriginRightLocal, out GazeDirectionRightLocal)) { }
                            else { Debug.LogWarning("NoRightEyeInfo"); }

                            //if (SRanipal_Eye_v2.GetGazeRay(GazeIndex.COMBINE, out GazeOriginCombinedLocal, out GazeDirectionCombinedLocal)) { }
                            //else { Debug.LogWarning("NoCombinedEyeInfo"); }
                            GazeOriginCombinedLocal = ComputeAverage(GazeOriginRightLocal, GazeOriginLeftLocal);
                            GazeDirectionCombinedLocal = ComputeAverage(GazeDirectionLeftLocal, GazeDirectionRightLocal);
                        }


                        //   /*

                        Vector3 GazeDirectionLeft = Camera.main.transform.TransformDirection(GazeDirectionLeftLocal);
                        Vector3 GazeDirectionRight = Camera.main.transform.TransformDirection(GazeDirectionRightLocal);
                        Vector3 GazeDirectionCombined = Camera.main.transform.TransformDirection(GazeDirectionCombinedLocal);

                        Vector3 startPosLeft = Camera.main.transform.position - Camera.main.transform.right * 0.031f;
                        Vector3 endPosLeft = startPosLeft + GazeDirectionLeft * LengthOfRay;
                        Vector3 startPosRight = Camera.main.transform.position + Camera.main.transform.right * 0.031f;
                        Vector3 endPosRight = startPosRight + GazeDirectionRight * LengthOfRay;
                        if (LeftRayShow)
                        {
                            GazeRayRendererLeft.SetPosition(0, startPosLeft);
                            GazeRayRendererLeft.SetPosition(1, startPosLeft + GazeDirectionLeft * LengthOfRay);
                        }
                        if (RightRayShow)
                        {
                            GazeRayRendererRight.SetPosition(0, startPosRight);
                            GazeRayRendererRight.SetPosition(1, startPosRight + GazeDirectionRight * LengthOfRay);
                        }
                        Vector3 _start = Camera.main.transform.position;
                        Vector3 _end = Camera.main.transform.position + GazeDirectionCombined * LengthOfRay;
                        if (CombinedRayShow)
                        {
                            GazeRayRendererCombined.SetPosition(0, _start);
                            GazeRayRendererCombined.SetPosition(1, _end);
                        }
                        LineTraceDesk(startPosLeft, GazeDirectionLeft, Pos.left);
                        LineTraceDesk(startPosRight, GazeDirectionRight, Pos.right);
                        DoLineTraceForDesk(_start, GazeDirectionCombined, Pos.combined);

                 //       */
                    }
                }
                enum Pos {combined, left, right }

                void LineTraceDesk(Vector3 start, Vector3 dir, Pos pos)
                {
                    RaycastHit[] _hits = Physics.RaycastAll(start, dir, 1.5f);
                    //Ray _ray = new Ray(start, dir);
                    //var nonAllocArr = NonAllocRaycastBuffer;
                    //RaycastHit[] _hits = Physics.RaycastNonAlloc(_ray, 1.5f);

                    if (_hits.Length > 0)
                    {
                        foreach (var e in _hits)
                        {
                            if (e.collider.CompareTag("desk"))       // Desk VR Collider
                            {
                                if (pos == Pos.left)
                                {
                                    LeftPos.transform.position = e.point;
                                    break;
                                }
                                if (pos == Pos.right)
                                {
                                    RightPos.transform.position = e.point;
                                    break;
                                }
                            }
                        }
                    }
                }
                void DoLineTraceForDesk (Vector3 start, Vector3 direction,  Pos position)
                {
                 //   RaycastHit _hit;
                    int layer_mask_onlyDeskEyeTracker = LayerMask.GetMask("Default", "TransparentFX", "Ignore Raycast", "Water", "UI", "DeskPlate"); 
                    int layer_mask_onlyPlates = LayerMask.GetMask("Default", "TransparentFX", "Ignore Raycast", "Water", "UI", "DeskEyeTrackLayer");

                    RaycastHit[] _hits = Physics.RaycastAll(start, direction, 1.5f);

                    if (_hits.Length > 0)
                    {
                        bool _plateCol = false;
                        foreach (var e in _hits)
                        {

                            if(e.collider.CompareTag("desk"))       // Desk VR Collider
                            {
                                float _FOV = BerechneWinkelabweichung(Camera.main.transform.forward, direction);

                                DebugTextPos.transform.position = e.point;
                                DebugText.text = DebugTextPos.transform.localPosition.ToString() + "__" + _FOV;

                                // Save Data to drive
                                if (_vsearch.GameState == s_VSearchControl.GameStates.InExperiment && _roomController.GetOverallGameState() == s_RoomController.OverallGameStates.InGame && _vsearch.ActualBlockCounter!= 0)
                                {
                                    File.AppendAllText(_fileLoc, "\n"+ _vpNum + ";" + _vsearch.ActualBlockCounter + ";" + _vsearch.ActualTrialCounter + ";" + Time.realtimeSinceStartup +";" + DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss.fff") + ";"+ LeftPos.transform.localPosition.x + ";" + LeftPos.transform.localPosition.z+ ";" + RightPos.transform.localPosition.x + ";" + RightPos.transform.localPosition.z + ";" + _FOV + ";" + e.distance + ";" + (_was_click?"1":"0"));
                                }
                            }
                            if(e.collider.CompareTag("plate"))      // Plate Collider VR
                            {

                                var _plate = e.collider.GetComponentInParent<s_SelectPlate>();
                                if(s_VSearchControl.con.actualWatchedPlate != _plate && s_VSearchControl.con.actualWatchedPlate != null)
                                {
                                    s_VSearchControl.con.actualWatchedPlate.ChangeBeeingWatched(false);
                                }
                                s_VSearchControl.con.actualWatchedPlate = _plate;
                                _plate.ChangeBeeingWatched(true);
                                _actualCounter = 0;
                                _plateCol = true;
                            }
                        }
                        if( !_plateCol ) 
                        {
                            DoCheckForRemoveActualWatchedPlate();
                        }
                    }
                    else
                    {
                        DoCheckForRemoveActualWatchedPlate();
                        // s_VSearchControl.con.actualWatchedPlate = null;
                        DebugText.text = "NO";
                    }
                }

                void DoCheckForRemoveActualWatchedPlate ()
                {
                    if (s_VSearchControl.con.actualWatchedPlate != null)
                    {
                        _actualCounter++;

                        if (_actualCounter > _FRAMETOLERANC)
                        {
                            s_VSearchControl.con.actualWatchedPlate.ChangeBeeingWatched(false);
                            s_VSearchControl.con.actualWatchedPlate = null;
                            _actualCounter = 0;
                        }
                    }
                }


                const int _FRAMETOLERANC = 6; // Frames that are waited if on same target still
                int _actualCounter = 0;

                private void Release()
                {
                    if (eye_callback_registered == true)
                    {
                        SRanipal_Eye_v2.WrapperUnRegisterEyeDataCallback(Marshal.GetFunctionPointerForDelegate((SRanipal_Eye_v2.CallbackBasic)EyeCallback));
                        eye_callback_registered = false;
                    }
                }

                [MonoPInvokeCallback]
                private static void EyeCallback(ref EyeData_v2 eye_data)
                {
                    eyeData_l = eye_data;
                }

                float BerechneWinkelabweichung(Vector3 vectorA, Vector3 vectorB)
                {
                    float dotProduct = Vector3.Dot(vectorA, vectorB);
                    float normA = vectorA.magnitude;
                    float normB = vectorB.magnitude;

                    float angleRad = Mathf.Acos(dotProduct / (normA * normB));
                    float angleDeg = Mathf.Rad2Deg * angleRad;

                    return angleDeg;
                }
            }
        }
    }
}
