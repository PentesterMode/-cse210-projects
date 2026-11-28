using System;
namespace OnlineOrdering
{
    public class Address
    {
        private string _streetAddress;
        private string _city;
        private string _stateOrProvince;
        private string _country;

        public Address(string streetAddress, string city, string stateOrProvince, string country)
        {
            _streetAddress = streetAddress;
            _city = city;
            _stateOrProvince = stateOrProvince;
            _country = country;
        }

        public bool IsInZim()
        {
            string normalized = _country.Trim().ToLower();
            return normalized == "zim" || normalized == "zimbabwe" || normalized == "zimbabwe";
        }
        public string GetFullAddressString()
        {
            return $"{_streetAddress}\n{_city}, {_stateOrProvince}\n{_country}";
        }
    }
    
}
