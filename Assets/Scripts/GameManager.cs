using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
	#region Singleton class: GameManager

	public static GameManager Instance;

	void Awake()
	{
		if (Instance == null) {
			Instance = this;
		}
	}

	#endregion

	Camera cam;

	public Ball ball;
	public Trajectory trajectory;
	[SerializeField] float pushForce = 4f;

	bool isDragging = false;

	Vector2 startPoint;
	Vector2 endPoint;
	Vector2 direction;
	Vector2 force;
	float distance;

	public static int score = 0;
	public TMP_Text scoreText;

	//---------------------------------------
	void Start()
	{
		cam = Camera.main;
		ball.DesactivateRb();
	}

	void Update()
	{
		if (Input.GetMouseButtonDown(0)) {
			isDragging = true;
			OnDragStart();
		}
		if (Input.GetMouseButtonUp(0)) {
			isDragging = false;
			OnDragEnd();
		}

		if (isDragging) {
			OnDrag();
		}

		handleScore();
	}

	//-Drag--------------------------------------
	void OnDragStart()
	{
		ball.DesactivateRb();
		startPoint = cam.ScreenToWorldPoint(Input.mousePosition);

		trajectory.Show();
	}

	void OnDrag()
	{
		endPoint = cam.ScreenToWorldPoint(Input.mousePosition);
		distance = Vector2.Distance(startPoint, endPoint);
		direction = (startPoint - endPoint).normalized;
		force = direction * distance * pushForce;

		//just for debug
		Debug.DrawLine(startPoint, endPoint);


		trajectory.UpdateDots(ball.pos, force);
	}

	void OnDragEnd()
	{
		//push the ball
		ball.ActivateRb();

		ball.Push(force);

		trajectory.Hide();
	}

	public static void addScore(int x = +1)
	{
		score += x;
	}

	public static void restartScene() {
		int idx = SceneManager.GetActiveScene().buildIndex;

		SceneManager.LoadScene(idx);
	}


    public static void goNextScene()
	{
        int totScenes = SceneManager.sceneCountInBuildSettings;
        int idx = SceneManager.GetActiveScene().buildIndex;

        SceneManager.LoadScene((idx + 1) % totScenes);
    }

	public static void onGoalReached()
	{
		GameManager.addScore(+1);

		GameManager.goNextScene();
    }

	private void handleScore()
	{
		scoreText.text = "Score: " + GameManager.score;
	}

}
