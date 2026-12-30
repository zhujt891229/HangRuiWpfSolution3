using Prism.Events;

namespace HangRuiTube.Infrastructure;

public class LanguageChangedEvent : PubSubEvent<string> { }

public class NavigateToEvent : PubSubEvent<string> { }

public class ScreenCleanRequestedEvent : PubSubEvent<bool> { }

public class CalibrationRequestedEvent : PubSubEvent { }
