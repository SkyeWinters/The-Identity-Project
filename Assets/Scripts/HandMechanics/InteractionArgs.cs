using UnityEngine.XR.Interaction.Toolkit;

namespace HandMechanics
{
    public class InteractionArgs
    {
        /// <summary>
        /// Will be true if the left hand is interacting with the object.
        /// </summary>
        public bool IsLeftHand { get; }
    
        /// <summary>
        /// Returns the reference to the controller that is interacting with the object.
        /// </summary>
        public IXRSelectInteractor Interactor { get; }
        
        public InteractionArgs(bool isLeftHand, IXRSelectInteractor interactor)
        {
            IsLeftHand = isLeftHand;
            Interactor = interactor;
        }
    }
}