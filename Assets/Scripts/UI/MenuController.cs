using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Game = Player.PlayerController;
using Skill = Player.Modules.SkillController;

namespace UI
{
	public class MenuController : MonoBehaviour
	{
		public static MenuController Menu { get; private set; }

		[SerializeField] GameObject pauseMenu;
		[SerializeField] GameObject retryMenu;
		[SerializeField] GameObject winMenu;
		[SerializeField] GameObject skillMenu;
		Skill _skillController;

		void Awake() => Menu = this;

		void Start()
		{
			if (Game.Player == null)
			{
				Debug.LogError("MenuController could not find the PlayerController in the scene.", this);
				return;
			}

			_skillController = Game.Player.GetComponent<Skill>();
			bool needsRuntimeListeners = _skillController == null || !_skillController.HasUpgradeButtons;
			if (_skillController == null)
				_skillController = Game.Player.gameObject.AddComponent<Skill>();

			Button healButton = FindSkillButton("Heal");
			Button hpButton = FindSkillButton("HP");
			Button skillButton = FindSkillButton("Skill");
			if (healButton == null || hpButton == null || skillButton == null) return;

			_skillController.BindUpgradeButtons(healButton, hpButton, skillButton);
			if (!needsRuntimeListeners) return;

			healButton.onClick.AddListener(() => _skillController.Upgrade(1));
			hpButton.onClick.AddListener(() => _skillController.Upgrade(2));
			skillButton.onClick.AddListener(() => _skillController.Upgrade(3));
		}

		public void PauseMenu(bool pause) => SetMenu(pauseMenu, pause, pause);
		public void RetryMenu() => SetMenu(retryMenu);
		public void WinMenu() => SetMenu(winMenu);
		public void SkillMenu(bool active = true)
		{
			if (active && _skillController != null)
				_skillController.ResetUpgradeOptions();

			SetMenu(skillMenu, active, active);
		}

		Button FindSkillButton(string buttonName)
		{
			Transform buttonTransform = skillMenu.transform.Find(buttonName);
			if (buttonTransform != null && buttonTransform.TryGetComponent(out Button button))
				return button;

			Debug.LogError($"Skills Menu is missing a Button named '{buttonName}'.", skillMenu);
			return null;
		}

		void SetMenu(GameObject menu, bool active = true, bool pause = false)
		{
			Time.timeScale = pause ? 0 : 1;
			menu.SetActive(active);
		}

		public async void Retry()
		{
			await Awaitable.WaitForSecondsAsync(0.75f);
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		}
		public void Quit() => Application.Quit();
	}
}
