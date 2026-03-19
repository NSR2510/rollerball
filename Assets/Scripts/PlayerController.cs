using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public GameManager gameManager;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Collectible")) return;

        other.gameObject.SetActive(false);

        if (gameManager == null)
        {
            Debug.LogError("PlayerController: gameManager is not assigned in the Inspector.");
            return;
        }

        gameManager.RegisterCollectibleCollected();
    }
}