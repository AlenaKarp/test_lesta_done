namespace Client
{
    interface IEntryModel
    {
        public bool accountCreated { get; }
        public bool serverConnected { get; }
    }

    interface IEntryController
    {
        void CreateAccount();
        void DeleteAccount();
        void Connect();
    }
}
