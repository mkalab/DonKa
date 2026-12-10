using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DonKa;

namespace DonKa
{
    public enum DrumInput
    {
        Don,
        Ka
    }
    public class InputHandler : MonoBehaviour
    {
        [SerializeField] private KeyCode[] donKeys = { KeyCode.F, KeyCode.J };
        [SerializeField] private KeyCode[] kaKeys = { KeyCode.D, KeyCode.K };
        public event Action<DrumInput> DrumHit;
        public event Action<DrumInput, DrumSide> DrumPressed;
        private DrumSide _autoSide;

        private void Update()
        {
            for (int i = 0; i < donKeys.Length; i++)
            {
                if (Input.GetKeyDown(donKeys[i])) Raise(DrumInput.Don, SideOf(i));
            }

            for (int i = 0; i < kaKeys.Length; i++)
            {
                if (Input.GetKeyDown(kaKeys[i])) Raise(DrumInput.Ka, SideOf(i));
            }

        }

        static DrumSide SideOf(int keyIndex) => keyIndex % 2 == 0 ? DrumSide.Left : DrumSide.Right;

        void Raise(DrumInput drum, DrumSide side)
        {
            DrumHit?.Invoke(drum);
            DrumPressed?.Invoke(drum, side);
        }

        public void Simulate(DrumInput drum)
        {
            _autoSide = _autoSide == DrumSide.Left? DrumSide.Right : DrumSide.Left;
            Raise(drum, _autoSide);
        }
    }
}