// 역할: 예제용 벽 오브젝트로, 공을 막아 앞 칸에서 반대 방향으로 튕긴다.
// 의존: GridObject(상속), BallMovement
// 팀원이 새 오브젝트를 만들 때 참고하는 예제다.

using Pioneer.Ball;

namespace Pioneer.Objects
{
    // 예제용 벽
    public class WallObject : GridObject
    {
        public override bool IsSolid => true;

        // 들어온 방향의 반대로 영구 이동을 바꾼다
        public override BallMovement CreateMovement(BallMovement current)
        {
            return BallMovement.Straight(current.Direction * -1);
        }
    }
}
