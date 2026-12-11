using Zenject;

namespace RoboConvoy
{
    public class GameAudioInstaller : Installer<GameAudioInstaller>
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<BattleSoundtrack>().AsSingle();
            Container.BindInterfacesTo<CombatSounds>().AsSingle();
            Container.BindInterfacesTo<UpgradeSounds>().AsSingle();
        }
    }
}
