using System.Runtime.CompilerServices;
using UnityEngine;

// Step 1: write the TreeOfBirds class in this file!
public class TreeOfBirds : MonoBehaviour
{
    [SerializeField] private GameObject[] _sparrows;
    [SerializeField] private float _interactiondistance;
    [SerializeField] private Transform _playerTransform;


    private void Update()
    {
        for (int i = 0; i < _sparrows.Length; i++) 
        {
            float distance = Vector3.Distance(_sparrows[i].transform.position, _playerTransform.position);
            if (distance <= _interactiondistance)
            {
                _sparrows[i].SetActive(true);
            }
        }
    }

}

