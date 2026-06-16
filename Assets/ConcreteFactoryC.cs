using UnityEngine;


namespace DesignPatterns.Factory
{
    public class ConcreteFactoryC : Factory
    {
        public ProductC m_Prefab;
        
        public override IProduct GetProduct (Vector3 position)
        {
            IProduct newGo = Instantiate(m_Prefab, position, Quaternion.identity);
            newGo.Initialize();
            return newGo;
        }
    }   
}

