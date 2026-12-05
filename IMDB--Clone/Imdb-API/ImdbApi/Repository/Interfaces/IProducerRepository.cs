using System.Collections.Generic;
using ImdbApi.Models.DB;
using ImdbApi.Models.RequestModel;

namespace ImdbApi.Repository.Interfaces
{
    public interface IProducerRepository
    {
        int Create(ProducerRequest producer);
        void Delete(int id);
        IEnumerable<Producer> Get();
        Producer Get(int id);
        void Update(ProducerRequest producer, int id);
    }
}