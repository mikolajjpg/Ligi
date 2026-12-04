using System.Collections.ObjectModel;

namespace Ligi.Core
{
    public abstract class Liga
    {
        private List<Pozycja> _tabela = [];
        public bool DodanieDruzyny(string druzyna)
        {
            if (string.IsNullOrEmpty(druzyna))
            {
                throw new ArgumentException("Nazwa drużyny nie może być pusta.");
            }
            druzyna = druzyna.Trim();

            if (CzyDruzynaIstnieje(druzyna))
            {
                return false;
            }

            Pozycja pozycja = new Pozycja(druzyna, 0, 0);
            _tabela.Add(pozycja);
            return true;
        }

        private bool CzyDruzynaIstnieje(string druzyna)
        {
            foreach (var pozycja in _tabela)
            {
                if(pozycja.Druzyna == druzyna)
                {
                    return true;
                }
            }
            return false;
        }
        

        public bool DodanieWynikow(string gospodarz, string gosc, int gospodarzPunkty, int goscPunkty)
        {
            (int punktyGospodarz, int punktyGosc) = Punkty(gospodarzPunkty, goscPunkty);
            
            var indexGospodarz = indexDruzyny(gospodarz);
            var pozycjaGospodarz = _tabela[indexGospodarz];
            _tabela[indexGospodarz] = pozycjaGospodarz with
            {
                Mecze = pozycjaGospodarz.Mecze + 1,
                Punkty = pozycjaGospodarz.Punkty + punktyGospodarz
            };

            var indexGosc = indexDruzyny(gosc);
            var pozycjaGosc = _tabela[indexGosc];
            _tabela[indexGosc] = pozycjaGosc with
            {
                Mecze = pozycjaGosc.Mecze + 1,
                Punkty = pozycjaGosc.Punkty + punktyGosc
            };

            var indexGosc = indexDruzyny(gosc);
            var pozycjaGosc = _tabela[indexGosc];

            return true;
        }

        private int indexDruzyny(string druzyna) 
        {
            for (int i = 0; i < _tabela.Count; i++)
            {
                if (_tabela[i].Druzyna == druzyna)
                {
                    return i;
                }
            }
            return -1;
        }

        public abstract (int punktyGospodarz, int punktyGosc) Punkty(int wynikGospodarz, int wynikGosc);

        public ReadOnlyCollection<Pozycja> Tabela => _tabela.AsReadOnly();
    }

}
