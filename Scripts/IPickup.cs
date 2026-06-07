using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoSDL2.Engine.Scripts
{
    public interface IPickup
    {
        public void DoEffect();

    }
    public interface IsShield
    {
        public void ProtectEffect();

    }

    public interface IsSlowdown
    {
        public void SlowDownEffect();

    }
}