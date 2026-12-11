using System.Collections.Generic;
using Game = Player.PlayerController;
using UnityEngine;
using static Gameplay.ScoreController;
using Enemy = AI.EnemyController;
using static UI.MenuController;
using Random = UnityEngine.Random;

namespace Gameplay
{
	public class GeneratorController : MonoBehaviour
	{
		internal static GeneratorController Generator { get; private set; }
		
		[SerializeField] Transform leftSpawn;
		[SerializeField] Transform rightSpawn;
		[SerializeField] Transform container;
		[SerializeField] List<Enemy.Group> enemiesList;
		[SerializeField, Min(0.1f)] float minInterval;
		[SerializeField, Min(0.1f)] float maxInterval;
		[SerializeField] List<GameObject> enemyTypes;

		internal int remaining;
		
		int _enemyCount;
		bool _checkConditions;
		bool _waitingForSkillMenu;
		int _roundsCompleted;
		List<Enemy.Group> _enemyGroupTemplates;
		List<GameObject> _availableEnemyTypes;
		[SerializeField, Range(0f, 1f)] float extraUpgradeChance = 0.5f;
		
		Vector2 GetSpawnPoint() => Random.Range(0, 2) == 0 ? leftSpawn.position : rightSpawn.position;

		void Awake() {
			Generator = this;
			_enemyGroupTemplates = new List<Enemy.Group>(enemiesList.Count);
			foreach (Enemy.Group enemies in enemiesList)
			{
				_enemyGroupTemplates.Add(new Enemy.Group { enemy = enemies.enemy, count = enemies.count });
				remaining += enemies.count;
			}

			_availableEnemyTypes = new List<GameObject>();
			if (enemyTypes != null)
			{
				foreach (GameObject enemyType in enemyTypes)
				{
					if (enemyType != null)
						_availableEnemyTypes.Add(enemyType);
				}
			}
		}

		void Start() => GenerateEnemies();

		void Update()
		{
			if (!_checkConditions || container.childCount != 0 || !Game.Player.health.live) return;
			CompleteRound();
		}

		void CompleteRound()
		{
			_roundsCompleted++;
			PrepareNextRound();
			_checkConditions = false;
			_waitingForSkillMenu = true;
			Menu.SkillMenu();
			Score.UpdateCount();
		}

		internal void ResumeAfterSkillSelection()
		{
			if (!_waitingForSkillMenu || !Game.Player.health.live) return;

			_waitingForSkillMenu = false;
			GenerateEnemies();
		}

		void PrepareNextRound()
		{
			enemiesList.Clear();
			remaining = 0;

			foreach (Enemy.Group group in _enemyGroupTemplates)
			{
				enemiesList.Add(new Enemy.Group { enemy = group.enemy, count = group.count });
				remaining += group.count;
			}

			for (int i = 0; i < _roundsCompleted; i++)
			{
				AddEnemyToNextRound();
			}
		}

		void AddEnemyToNextRound()
		{
			if (enemiesList.Count > 0 && Random.value < 0.5f)
			{
				enemiesList[Random.Range(0, enemiesList.Count)].count++;
				remaining++;
				return;
			}

			GameObject enemyPrefab = GetRandomEnemyPrefab();
			if (!enemyPrefab) return;

			enemiesList.Add(new Enemy.Group { enemy = enemyPrefab, count = 1 });
			remaining++;
		}

		GameObject GetRandomEnemyPrefab()
		{
			if (_availableEnemyTypes.Count > 0)
				return _availableEnemyTypes[Random.Range(0, _availableEnemyTypes.Count)];

			if (_enemyGroupTemplates.Count > 0)
				return _enemyGroupTemplates[Random.Range(0, _enemyGroupTemplates.Count)].enemy;

			return null;
		}

		int GetUpgradeTimes()
		{
			int round = _roundsCompleted + 1;
			int upgrades = round / 5;

			if (round % 3 == 0 && Random.value < extraUpgradeChance)
				upgrades++;

			return upgrades;
		}

		void UpgradeEnemy(GameObject enemyObject)
		{
			if (enemyObject.TryGetComponent(out Enemy enemy))
			{
				enemy.Upgrade(GetUpgradeTimes());
			}
		}

		async void GenerateEnemies()
		{
			while (remaining > 0 && Game.Player.health.live)
			{
				int index = Random.Range(0, enemiesList.Count);

				if (enemiesList[index].count <= 0)
				{
					enemiesList.RemoveAt(index);
					continue;
				}

				enemiesList[index].count--;
				remaining--;
				GameObject enemy = Instantiate(enemiesList[index].enemy, GetSpawnPoint(), Quaternion.identity, container);
				UpgradeEnemy(enemy);
				await Awaitable.WaitForSecondsAsync(Random.Range(minInterval, maxInterval));
			}

			enemiesList.Clear();
			_checkConditions = true;
		}
	}
}