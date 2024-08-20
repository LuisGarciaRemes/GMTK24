using System;
using System.Collections;
using Unity.FPS.Gameplay;
using UnityEngine;


//	This script handles automatic opening and closing sliding doors
//	It is fired by triggers and the door closes if found no character in the trigger area


//	Door status
public enum DoubleSlidingDoorStatus {
	Closed,
	Open,
	Animating
}

[RequireComponent(typeof(AudioSource))]
public class DoubleSlidingDoorController : MonoBehaviour {

	private DoubleSlidingDoorStatus status = DoubleSlidingDoorStatus.Closed;

	[SerializeField]
	private Transform halfDoorLeftTransform;	//	Left panel of the sliding door
	[SerializeField]
	public Transform halfDoorRightTransform;	//	Right panel of the sliding door

	[SerializeField]
	private float slideDistance	= 0.88f;		//	Sliding distance to open each panel the door

	private Vector3 leftDoorClosedPosition;
	private Vector3 leftDoorOpenPosition;

	private Vector3 rightDoorClosedPosition;
	private Vector3 rightDoorOpenPosition;

	[SerializeField]
	private float speed = 1f;					//	Spped for opening and closing the door
	[SerializeField] private float m_MinPlayerScale = 0f;
	[Header("Automatic Options")]
	[SerializeField] private bool m_IsAutomatic = false;

	[SerializeField] private float m_Delay = 1f;
	[Header("Hazard")] [SerializeField] private CrushingHazard m_CrushingHazard;

	//	Sound Fx
	[Header("Sounds")]
	[SerializeField]
	private AudioClip doorOpeningSoundClip;
	[SerializeField]
	public AudioClip doorClosingSoundClip;

	private AudioSource audioSource;
	private int objectsOnDoorArea	= 0;
	private bool isClosing = false;
	
	// Use this for initialization
	void Start () {
		leftDoorClosedPosition	= new Vector3 (0f, 0f, 0f);
		leftDoorOpenPosition	= new Vector3 (0f, 0f, slideDistance);

		rightDoorClosedPosition	= new Vector3 (0f, 0f, 0f);
		rightDoorOpenPosition	= new Vector3 (0f, 0f, -slideDistance);

		audioSource = GetComponent<AudioSource>();

		if (m_IsAutomatic)
		{
			StartCoroutine("Automatic");
		}

		if (m_CrushingHazard)
		{
			m_CrushingHazard.onCrushed += OnCrushed;
			m_CrushingHazard.onNotCrushed += OnNotCrushed;
		}
	}

	private void OnNotCrushed()
	{
		StartCoroutine ("OpenDoors");
	}

	private void OnCrushed()
	{
		//Kill player
		if(isClosing)
			PlayerCharacterController.activePlayer.Kill();
	}

	// Update is called once per frame
	void Update () {
		
		if(m_IsAutomatic)
			return;
		
		if (status != DoubleSlidingDoorStatus.Animating) {
			if (status == DoubleSlidingDoorStatus.Open) {
				if (objectsOnDoorArea == 0) {
					StartCoroutine ("CloseDoors");
				}
			}
		}
	}

	void OnTriggerEnter(Collider other) {
		
		if(m_IsAutomatic)
			return;
		
		if (other.CompareTag("Player") && PlayerCharacterController.activePlayer.playerScale > m_MinPlayerScale) {
			if (status != DoubleSlidingDoorStatus.Animating) {
				if (status == DoubleSlidingDoorStatus.Closed) {
					StartCoroutine ("OpenDoors");
				}
			}
			objectsOnDoorArea++;
		}
	}

	void OnTriggerStay(Collider other) {
		
	}

	void OnTriggerExit(Collider other) {
		if(m_IsAutomatic)
			return;
		
		//	Keep tracking of objects on the door
		if (other.CompareTag("Player")) {
			objectsOnDoorArea--;
			if (objectsOnDoorArea < 0)
			{
				objectsOnDoorArea = 0;
			}
		}
	}

	IEnumerator Automatic()
	{
		while (m_IsAutomatic)
		{
			if (status != DoubleSlidingDoorStatus.Animating) {
				if (status == DoubleSlidingDoorStatus.Open)
				{
					yield return new WaitForSeconds(m_Delay);
					StartCoroutine ("CloseDoors");
				}
				else if (status == DoubleSlidingDoorStatus.Closed)
				{
					yield return new WaitForSeconds(m_Delay);
					StartCoroutine ("OpenDoors");
				}
			}
			yield return null;
		}
	}

	IEnumerator OpenDoors () {
			if (doorOpeningSoundClip != null)
			{
				audioSource.PlayOneShot(doorOpeningSoundClip, 0.7F);
			}

			status = DoubleSlidingDoorStatus.Animating;

			float t = 0f;

			while (t < 1f)
			{
				t += Time.deltaTime * speed;

				halfDoorLeftTransform.localPosition = Vector3.Slerp(leftDoorClosedPosition, leftDoorOpenPosition, t);
				halfDoorRightTransform.localPosition = Vector3.Slerp(rightDoorClosedPosition, rightDoorOpenPosition, t);

				yield return null;
			}

			status = DoubleSlidingDoorStatus.Open;
		}

	IEnumerator CloseDoors ()
	{
		if (doorClosingSoundClip != null)
			{
				audioSource.PlayOneShot(doorClosingSoundClip, 0.7F);
			}

			status = DoubleSlidingDoorStatus.Animating;

			float t = 0f;

			isClosing = true;
			while (t < 1f)
			{
				t += Time.deltaTime * speed;

				halfDoorLeftTransform.localPosition = Vector3.Slerp(leftDoorOpenPosition, leftDoorClosedPosition, t);
				halfDoorRightTransform.localPosition = Vector3.Slerp(rightDoorOpenPosition, rightDoorClosedPosition, t);

				yield return null;
			}

			isClosing = false;
			status = DoubleSlidingDoorStatus.Closed;
	}

	//	Forced door opening
	public bool DoOpenDoor () {

		if (status != DoubleSlidingDoorStatus.Animating) {
			if (status == DoubleSlidingDoorStatus.Closed) {
				StartCoroutine ("OpenDoors");
				return true;
			}
		}

		return false;
	}

	//	Forced door closing
	public bool DoCloseDoor () {

		if (status != DoubleSlidingDoorStatus.Animating) {
			if (status == DoubleSlidingDoorStatus.Open) {
				StartCoroutine ("CloseDoors");
				return true;
			}
		}

		return false;
	}
}
