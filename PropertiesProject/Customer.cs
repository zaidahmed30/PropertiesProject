using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropertiesProject
{
    //If define variable public instead of making its property for getting and setting the
    //value then we cannot apply condition to it for applying the condition to the value we
    //need to make property for that variable.
    public class Customer
    {
        int _Custid;
        bool _Status;
        string _Cname, _State;
        double _Balance;
        Cities _City;
        public Customer(int Custid, bool Status, string Cname, double Balance, Cities City, string State)//, string Country)
        {
            _Custid = Custid;
            _Status = Status;
            _Cname = Cname;
            _Balance = Balance;
            _City = City;
            _State = State;
            //this.Country = Country;
        }
        public int Custid
        {
            get { return _Custid; }
        }
        public bool Status
        {
            get { return _Status; }
            set { _Status = value; }
        }
        public string Cname
        {
            get { return _Cname; }
            set
            {
                if (_Status == true)
                    _Cname = value;
            }
        }
        public double Balance
        {
            get { return _Balance; }
            set
            {
                if (_Status == true)
                {
                    if (value >= 500)
                        _Balance = value;
                }

            }
        }
        public Cities City
        {
            get { return _City; }
            set
            {
                if(_Status == true)
                   _City = value;
            }
        }
        public string State
        {
            get { return _State; }
            protected set
            {
                if (_Status == true)
                    _State = value;
            }
        }
        //Auto-Implemented or Automatic Property (Introduced in 3.0 version of C#)
        //Auto-Property Initializer (Introduced in 6.0 version of C#)
        public string Country
        {
            get; //set;
        } = "India";

    }
}
