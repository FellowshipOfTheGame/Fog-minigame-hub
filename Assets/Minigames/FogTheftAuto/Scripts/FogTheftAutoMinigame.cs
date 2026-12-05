using System.Collections.Generic;
using System.Linq;
using FogHub;
using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

namespace FogHub.Minigames.FogTheftAuto
{
    /// <summary>
    /// Fog Theft Auto — por Nícolas
    ///
    /// Como funciona:
    ///  - Chame Win() quando o jogador vencer e Lose() quando ele perder.
    ///  - Se o tempo acabar antes, vale a opção "Win On Timeout" do arquivo FogTheftAuto.asset.
    ///  - IsPlaying diz se o jogo está valendo. Use Time.deltaTime nos movimentos.
    ///  - Dê Play nesta cena para testar: a cada rodada o nível sobe (1, 2, 3...) para você ver todas as dificuldades.
    ///
    /// Dificuldade (o jogo PRECISA ficar mais difícil com o nível):
    ///  - ByDifficulty(fácil, difícil) devolve um valor entre os dois conforme o nível. Ex.: velocidade, quantidade.
    ///  - Level (1 até MaxLevel) serve para mudanças em degraus. Ex.: if (Level >= 3) { mais um inimigo }.
    ///  - O hub já diminui o tempo (Duration At Max Level no FogTheftAuto.asset) e acelera o jogo (Time.timeScale).
    /// </summary>
    public class FogTheftAutoMinigame : Minigame
    {
        [Header("Dificuldade: valor no nível 1 → valor no nível máximo")]
        [SerializeField] float carSpeedEasy = 15.0f;
        [SerializeField] float CarSpeedHard = 30.0f;

        [SerializeField] float intervalBetweenCarsEasy = 2.0f;
        [SerializeField] float intervalBetweenCarsHard = 0.85f;

        [SerializeField] GameObject lanes;
        [SerializeField] List<GameObject> cars;

        [SerializeField] GameObject playerObject;
        [SerializeField] GameObject roadObject;
        [SerializeField] float xOffset;

        Road road;

        List<Vector3> lanesPositions = new();
        Player player;

        float carSpeed;
        float intervalBetweenCars;
        float timeForNextCar = 1.0f;
        int spawnBatch;

        // Chamado quando o jogo começa (logo depois da instrução sumir da tela).
        protected override void OnMinigameStart()
        {
            foreach (Transform transform in lanes.transform)
            {
                lanesPositions.Add(transform.position);
            }

            player = playerObject.GetComponent<Player>();

            if(player == null)
            {
                Debug.LogError("Couldn't find player component");
                return;
            }

            player.Initialize(lanesPositions.Select(u => u.y).ToList());

            
            Player.Crashed += Lose;

            carSpeed = ByDifficulty(carSpeedEasy, CarSpeedHard);
            intervalBetweenCars = ByDifficulty(intervalBetweenCarsEasy, intervalBetweenCarsHard);

            switch (Level)
            {
                case 1:
                    spawnBatch = 2;
                    break;
                case 2:
                case 3:
                    spawnBatch = 3;
                    break;
                case 4:
                case 5:
                    spawnBatch = 4;
                    break;
            }

            road = roadObject.GetComponent<Road>();
            road.speed = carSpeed;
            
            Player.Crashed += StopRoad;
        }

        void SpawnCars()
        {
            List<Vector3> lanesClone = new List<Vector3>(lanesPositions);
            for(int i = 0; i < spawnBatch; i++)
            {
                int len = lanesClone.Count;
                int index = Random.Range(0, len);

                Vector3 offset = new Vector3(Random.Range(-xOffset, xOffset), 0);

                Vector3 lanePos = lanesClone[index] + offset;

                GameObject carPrefab = cars[Random.Range(0, cars.Count)];
                GameObject carInstance = Instantiate(carPrefab, lanePos, Quaternion.identity);
                carInstance.GetComponent<Car>().speed = carSpeed;


                lanesClone.RemoveAt(index);
            }
        }

        void StopRoad()
        {
            road.speed = 0;
        }

        void Update()
        {
            if (!IsPlaying) return;

            float delta = Time.deltaTime;

            timeForNextCar -= delta;
            if(timeForNextCar <= 0.0f)
            {
                SpawnCars();
                timeForNextCar = intervalBetweenCars;
            }
        }

        // Chamado quando o jogo termina (vitória, derrota ou fim do tempo).
        // O jogo ainda roda ~1 segundo depois disso, dá para mostrar uma animação.
        protected override void OnMinigameEnd(bool won)
        {
            Player.Crashed -= Lose;
            Player.Crashed -= StopRoad;
        }
    }
}
