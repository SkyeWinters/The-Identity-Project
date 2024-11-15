using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine.XR.Hands.Gestures;

namespace UnityEngine.XR.Hands.Samples.Gestures.DebugTools
{
    /// <summary>
    /// Controls the debug UI for finger state values by setting that values in each <see cref="XRFingerStateDebugUI"/>.
    /// </summary>
    public class XRAllFingerShapesDebugUI : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("The handedness to get the finger states for.")]
        Handedness m_Handedness;

        [SerializeField]
        [Tooltip("The five debugs graphs for each finger in the order of Thumb to Little.")]
        XRFingerShapeDebugUI[] m_XRFingerShapeDebugGraphs = new XRFingerShapeDebugUI[5];

        XRFingerShape[] m_XRFingerShapes;

        static List<XRHandSubsystem> s_SubsystemsReuse = new List<XRHandSubsystem>();

        /// <summary>
        /// The graphs for each finger, indexed by <see cref="XRHandFingerID"/>.
        /// </summary>
        public XRFingerShapeDebugUI[] xrFingerShapeDebugGraphs => m_XRFingerShapeDebugGraphs;

        void Start()
        {
            if (m_Handedness == Handedness.Invalid)
            {
                Debug.LogWarning($"The Handedness property of { GetType() } is set to Invalid and will default to Right.", this);
                m_Handedness = Handedness.Right;
            }

            m_XRFingerShapes = new XRFingerShape[(int)XRHandFingerID.Little - (int)XRHandFingerID.Thumb + 1];
            UpdateFingerNames();
        }

        void UpdateFingerNames()
        {
            for (var i = 0; i < m_XRFingerShapeDebugGraphs.Length; i++)
                m_XRFingerShapeDebugGraphs[i].SetFingerName(((XRHandFingerID)i).ToString());
        }

        [Button]
        public void PrintFingerPositions()
        {
            var subsystem = TryGetSubsystem();
            if (subsystem == null)
                return;

            var hand = m_Handedness == Handedness.Left ? subsystem.leftHand : subsystem.rightHand;
            for (var fingerIndex = (int)XRHandFingerID.Thumb;
                 fingerIndex <= (int)XRHandFingerID.Little;
                 ++fingerIndex)
            {
                m_XRFingerShapes[fingerIndex] = hand.CalculateFingerShape(
                    (XRHandFingerID)fingerIndex, XRFingerShapeTypes.All);
                
                var fullCurl = m_XRFingerShapes[fingerIndex].TryGetFullCurl(out var x) ? x : -1;
                var baseCurl = m_XRFingerShapes[fingerIndex].TryGetBaseCurl(out var y) ? y : -1;
                var tipCurl = m_XRFingerShapes[fingerIndex].TryGetTipCurl(out var z) ? z : -1;
                var pinch = m_XRFingerShapes[fingerIndex].TryGetPinch(out var a) ? a : -1;
                var spread = m_XRFingerShapes[fingerIndex].TryGetSpread(out var b) ? b : -1;
                Debug.Log($"Finger {fingerIndex}:\n" +
                          $"Full Curl: {fullCurl}\n" +
                          $"Base Curl: {baseCurl}\n" +
                          $"Tip Curl: {tipCurl}\n" +
                          $"Pinch: {pinch}\n" +
                          $"Spread: {spread}");
            }
        }

        [Button]
        public void SaveFingerPositions(XRHandShape output)
        {
            var subsystem = TryGetSubsystem();
            if (subsystem == null)
                return;

            var hand = m_Handedness == Handedness.Left ? subsystem.leftHand : subsystem.rightHand;
            output.fingerShapeConditions = new List<XRFingerShapeCondition>();
            
            for (var fingerIndex = (int)XRHandFingerID.Thumb;
                 fingerIndex <= (int)XRHandFingerID.Little;
                 ++fingerIndex)
            {
                m_XRFingerShapes[fingerIndex] = hand.CalculateFingerShape(
                    (XRHandFingerID)fingerIndex, XRFingerShapeTypes.All);
                

                var fingerTargets = new List<XRFingerShapeCondition.Target>();
                if (m_XRFingerShapes[fingerIndex].TryGetFullCurl(out var fullCurl))
                {
                    fingerTargets.Add(CreateTarget(XRFingerShapeType.FullCurl, fullCurl));
                }
                if (m_XRFingerShapes[fingerIndex].TryGetBaseCurl(out var baseCurl))
                {
                    fingerTargets.Add(CreateTarget(XRFingerShapeType.BaseCurl, baseCurl));
                }
                if (m_XRFingerShapes[fingerIndex].TryGetTipCurl(out var tipCurl))
                {
                    fingerTargets.Add(CreateTarget(XRFingerShapeType.TipCurl, tipCurl));
                }
                if (m_XRFingerShapes[fingerIndex].TryGetPinch(out var pinch))
                {
                    fingerTargets.Add(CreateTarget(XRFingerShapeType.Pinch, pinch));
                }
                if (m_XRFingerShapes[fingerIndex].TryGetSpread(out var spread))
                {
                    fingerTargets.Add(CreateTarget(XRFingerShapeType.Spread, spread));
                }
                
                var fingerShapeCondition = new XRFingerShapeCondition
                {
                    fingerID = (XRHandFingerID)fingerIndex,
                    targets = fingerTargets.ToArray()
                };
                output.fingerShapeConditions.Add(fingerShapeCondition);
            }
        }

        private XRFingerShapeCondition.Target CreateTarget(XRFingerShapeType type, float desired)
        {
            var target = new XRFingerShapeCondition.Target
            {
                shapeType = type,
                desired = desired,
                upperTolerance = 0.1f,
                lowerTolerance = 0.1f
            };
            return target;
        }
        
        void Update()
        {
            var subsystem = TryGetSubsystem();
            if (subsystem == null)
                return;

            var hand = m_Handedness == Handedness.Left ? subsystem.leftHand : subsystem.rightHand;
            for (var fingerIndex = (int)XRHandFingerID.Thumb;
                 fingerIndex <= (int)XRHandFingerID.Little;
                 ++fingerIndex)
            {
                m_XRFingerShapes[fingerIndex] = hand.CalculateFingerShape(
                    (XRHandFingerID)fingerIndex, XRFingerShapeTypes.All);
                UpdateFingerShapeUIs(fingerIndex);
            }
        }

        void UpdateFingerShapeUIs(int fingerIndex)
        {
            var graph = m_XRFingerShapeDebugGraphs[fingerIndex];
            var shapes = m_XRFingerShapes[fingerIndex];
            for (var i = 0; i < m_XRFingerShapeDebugGraphs.Length; i++)
            {
                if (shapes.TryGetFullCurl(out var fullCurl))
                    graph.SetFingerShape((int)XRFingerShapeType.FullCurl, fullCurl);
                else
                    graph.HideFingerShape((int)XRFingerShapeType.FullCurl);

                if (shapes.TryGetBaseCurl(out var baseCurl))
                    graph.SetFingerShape((int)XRFingerShapeType.BaseCurl, baseCurl);
                else
                    graph.HideFingerShape((int)XRFingerShapeType.BaseCurl);

                if (shapes.TryGetTipCurl(out var tipCurl))
                    graph.SetFingerShape((int)XRFingerShapeType.TipCurl, tipCurl);
                else
                    graph.HideFingerShape((int)XRFingerShapeType.TipCurl);

                if (shapes.TryGetPinch(out var pinch))
                    graph.SetFingerShape((int)XRFingerShapeType.Pinch, pinch);
                else
                    graph.HideFingerShape((int)XRFingerShapeType.Pinch);

                if (shapes.TryGetSpread(out var spread))
                    graph.SetFingerShape((int)XRFingerShapeType.Spread, spread);
                else
                    graph.HideFingerShape((int)XRFingerShapeType.Spread);
            }
        }

        static XRHandSubsystem TryGetSubsystem()
        {
            SubsystemManager.GetSubsystems(s_SubsystemsReuse);
            return s_SubsystemsReuse.Count > 0 ? s_SubsystemsReuse[0] : null;
        }
    }
}
