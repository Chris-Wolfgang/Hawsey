using System;

namespace Wolfgang.Hawsey.Engine.Bidding;

/// <summary>
/// Represents an action a player can take during the bidding phase.
/// </summary>
public abstract class BidAction
{
    private BidAction()
    {
    }



    /// <summary>
    /// A pass — the player does not bid.
    /// </summary>
    public sealed class PassBid : BidAction, IEquatable<PassBid>
    {
        /// <summary>
        /// Gets a shared instance. A pass carries no data, so every instance is equal to
        /// this one and any of them can be used in its place.
        /// </summary>
        public static PassBid Instance { get; } = new PassBid();



        /// <summary>
        /// Determines whether <paramref name="other"/> is also a <see cref="BidAction.PassBid"/>.
        /// </summary>
        /// <param name="other">The bid to compare with.</param>
        /// <returns><see langword="true"/> when <paramref name="other"/> is not <see langword="null"/>.</returns>
        public bool Equals(PassBid? other) => other is not null;



        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is PassBid;



        /// <inheritdoc/>
        // Below zero, so it is never the hash code of a legal NumberBid (its amount).
        public override int GetHashCode() => -1;
    }



    /// <summary>
    /// A numeric bid for a specific number of tricks.
    /// </summary>
    public sealed class NumberBid : BidAction, IEquatable<NumberBid>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BidAction.NumberBid"/> class.
        /// </summary>
        /// <param name="amount">The number of tricks being bid.</param>
        public NumberBid(int amount)
        {
            Amount = amount;
        }



        /// <summary>
        /// Gets the number of tricks being bid.
        /// </summary>
        public int Amount { get; }



        /// <summary>
        /// Determines whether <paramref name="other"/> bids the same <see cref="Amount"/>.
        /// </summary>
        /// <param name="other">The bid to compare with.</param>
        /// <returns><see langword="true"/> when both bid the same amount.</returns>
        public bool Equals(NumberBid? other) => other is not null && other.Amount == Amount;



        /// <inheritdoc/>
        public override bool Equals(object? obj) => Equals(obj as NumberBid);



        /// <inheritdoc/>
        public override int GetHashCode() => Amount;
    }



    /// <summary>
    /// A Hawsey bid — the player will attempt to take all 12 tricks alone.
    /// </summary>
    public sealed class HawseyBid : BidAction, IEquatable<HawseyBid>
    {
        /// <summary>
        /// Gets a shared instance. A Hawsey bid carries no data, so every instance is equal to
        /// this one and any of them can be used in its place.
        /// </summary>
        public static HawseyBid Instance { get; } = new HawseyBid();



        /// <summary>
        /// Determines whether <paramref name="other"/> is also a <see cref="BidAction.HawseyBid"/>.
        /// </summary>
        /// <param name="other">The bid to compare with.</param>
        /// <returns><see langword="true"/> when <paramref name="other"/> is not <see langword="null"/>.</returns>
        public bool Equals(HawseyBid? other) => other is not null;



        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is HawseyBid;



        /// <inheritdoc/>
        // Below zero, so it is never the hash code of a legal NumberBid (its amount).
        public override int GetHashCode() => -2;
    }
}
