// using System;
// using System.Collections;
// using UnityEngine;
//
// public enum EMeleeStateActions
// {
//     BasicAttack,
//     DashAttack,
//     AreaAttack,
//     UltimateAttack
// }
//
// public class MeleeState : BaseState
// {
//     //el subestado actual de este estado
//     private EMeleeStateActions _currentState;
//     EnemyFSM ownerEnemyFsm;
//     private BassEnemy enemyContext;
//
//     public override void OnEnter()
//     {
//         //el subestado inicial de este estado es el basic attack
//         _currentState = EMeleeStateActions.BasicAttack;
//     }
//
//     private void OnEnterSubstate()
//     {
//         switch (_currentState)
//         {
//             case EMeleeStateActions.BasicAttack:
//                 //1 va al jugador, esto implica movimiento y navmeshagent
//                 enemyContext.GoToTargetPlayer();
//                 //2 le pega
//                 //3 termina el golpe
//                 //4 se cambia a dash attack
//                 break;
//             case EMeleeStateActions.DashAttack:
//                 break;
//             case EMeleeStateActions.AreaAttack:
//                 break;
//             case EMeleeStateActions.UltimateAttack:
//                 break;
//             default:
//                 throw new ArgumentOutOfRangeException();
//         }
//     }
//
//     private IEnumerator DoBasicAttack()
//     {
//         //esperamos el tiempo que tardaría el ataque en realizarse
//         yield return new WaitForSeconds(1.0f);
//         //cuando ya acaba, pasamos al siguiente estado
//         
//     }
//     
//     public override void OnUpdate()
//     {
//         switch (_currentState)
//         {
//             case EMeleeStateActions.BasicAttack:
//                 //cuando está cerca del rango de ataque, hace el ataque
//                 Vector3 playerPosition = enemyContext.GetTargetPlayerPosition;
//                 Utilities.IsObjectInRange(transform.position, playerPosition, enemyContext.GetAttackRange());
//                 //hay que triggerear
//                 
//                 //1 va al jugador, esto implica movimiento y navmeshagent
//                 //2 le pega
//                 //3 termina el golpe
//                 //4 se cambia a dash attack
//                 break;
//             case EMeleeStateActions.DashAttack:
//                 break;
//             case EMeleeStateActions.AreaAttack:
//                 break;
//             case EMeleeStateActions.UltimateAttack:
//                 break;
//             default:
//                 throw new ArgumentOutOfRangeException();
//         }
//     }
//     
//     private void Awake()
//     {
//         stateName = "Melee";
//         ownerEnemyFsm = (EnemyFSM)OwnerFsm;
//         enemyContext = ownerEnemyFsm.EnemyContext;
//     }
// }