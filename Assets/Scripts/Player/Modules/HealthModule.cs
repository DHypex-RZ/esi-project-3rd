using UnityEngine;
using UnityEngine.UI;
using static Gameplay.ScoreController;
using static UI.MenuController;

namespace Player.Modules
{
	[RequireComponent(typeof(BoxCollider2D))]
	public class HealthModule: ModuleController
	{
		[SerializeField] int health;
		[SerializeField] Image healthBar;
		[SerializeField] ParticleSystem particles;
		
		float _currentHealth;

		internal bool live => _currentHealth > 0;

		protected override void Awake()
		{
			base.Awake();
			particles.Stop();
			_currentHealth = health;
		}
		
		public void ReceiveDamage(int damage)
		{
			particles.Play();
			controller.animator.Play("Hurt");
			_currentHealth -= damage;
			Score.UpdateScore();
			UpdateHealthBar();
			if (!live) Menu.RetryMenu();
		}

		

		internal void ReceiveHeal(int  heal)
		{
			_currentHealth = Mathf.Clamp(_currentHealth + heal, 0, health);
			UpdateHealthBar();
		}

		internal void UpgradeHealth()
		{
			health += 50;
			ReceiveHeal(50);
			UpdateHealthBar();
		}
		
		void UpdateHealthBar() => healthBar.fillAmount = live ? _currentHealth / health : 0;
	}
}