using System;
using ClaimDocument.Domain.ValueObjects;
using NUnit.Framework;

namespace ClaimDocument.Domain.UnitTests.ValueObjects
{
    public class ClaimNumberTests
    {
        [Test]
        public void Should_Create_ClaimNumber_When_Value_Is_Valid()
        {
            var claimNumber = new ClaimNumber("CL123");

            Assert.That(claimNumber.Value, Is.EqualTo("CL123"));
        }

        [Test]
        public void Should_Trim_Value()
        {
            var claimNumber = new ClaimNumber("  CL123  ");

            Assert.That(claimNumber.Value, Is.EqualTo("CL123"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Should_Throw_When_Value_Is_Invalid(string? value)
        {
            Assert.Throws<ArgumentException>(() => new ClaimNumber(value));
        }

        [Test]
        public void Should_Be_Equal_When_Values_Are_Equal()
        {
            var first = new ClaimNumber("CL123");
            var second = new ClaimNumber("CL123");

            Assert.That(first, Is.EqualTo(second));
            Assert.That(first.GetHashCode(), Is.EqualTo(second.GetHashCode()));
        }

        [Test]
        public void Should_Not_Be_Equal_When_Values_Are_Different()
        {
            var first = new ClaimNumber("CL123");
            var second = new ClaimNumber("CL456");

            Assert.That(first, Is.Not.EqualTo(second));
        }

        [Test]
        public void ToString_Should_Return_Value()
        {
            var claimNumber = new ClaimNumber("CL123");

            Assert.That(claimNumber.ToString(), Is.EqualTo("CL123"));
        }
    }
}
