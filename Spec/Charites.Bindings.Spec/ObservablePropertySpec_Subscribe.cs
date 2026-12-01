// Copyright (C) 2026 Fievus
//
// This software may be modified and distributed under the terms
// of the MIT license.  See the LICENSE file for details.
using Carna;
using NSubstitute;

namespace Charites.Windows.Mvc.Bindings;

[Context("Subscribe")]
class ObservablePropertySpec_Subscribe : FixtureSteppable
{
    ObservableProperty<string> Property { get; } = string.Empty.ToObservableProperty();

    List<IObserver<string>> Observers { get; } = [
        Substitute.For<IObserver<string>>(),
        Substitute.For<IObserver<string>>(),
        Substitute.For<IObserver<string>>()
    ];
    List<IDisposable> Subscriptions { get; } = [];

    [Example("When the observer is set to the ObservableProperty")]
    void Ex01()
    {
        When("the value is changed", () => Property.Value = "Value");
        Then("the observer should not receive the notification", () => Observers[0].DidNotReceive().OnNext(Arg.Any<string>()));

        When("the ObservableProperty is subscribed to by the observer", () => Subscriptions.Add(((IObservable<string>)Property).Subscribe(Observers[0])));
        When("the value is changed", () => Property.Value = "Value Changed");
        Then("the observer should receive the notification", () => Observers[0].Received().OnNext(Property.Value));

        Observers[0].ClearReceivedCalls();
        When("the subscription is disposed", () => Subscriptions[0].Dispose());
        When("the value is changed", () => Property.Value = "Value Changed Again");
        Then("the observer should not receive the notification", () => Observers[0].DidNotReceive().OnNext(Arg.Any<string>()));
    }

    [Example("When some observers are set to the ObservableProperty")]
    void Ex02()
    {
        Subscriptions.AddRange(Observers.Select(((IObservable<string>)Property).Subscribe));

        When("the value is changed", () => Property.Value = "Value");
        Then("all observers should not receive the notification", () => Observers.ForEach(observer => observer.Received().OnNext(Property.Value)));

        Observers.ForEach(observer => observer.ClearReceivedCalls());
        When("the subscription is disposed", () => Subscriptions[1].Dispose());
        When("the value is changed", () => Property.Value = "Value Changed");
        Then("the observer which subscription is disposed should be not receive the notification, others should receive the notification", () =>
        {
            Observers[0].Received().OnNext(Property.Value);
            Observers[1].DidNotReceive().OnNext(Arg.Any<string>());
            Observers[2].Received().OnNext(Property.Value);
        });
    }
}