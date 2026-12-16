#region Copyright (c) 2026 Technosoftware GmbH. All rights reserved
//-----------------------------------------------------------------------------
// Copyright (c) 2026 Technosoftware GmbH. All rights reserved
// Web: https://technosoftware.com
//
// The Software is subject to the Technosoftware GmbH MIT License, which can
// be found here:
// https://technosoftware.com/license/mit/
//
// The Software is based on the OPC Foundation UA Stack and the OPC Foundation
// MIT License. The complete license agreement for that can be found here:
// http://opcfoundation.org/License/MIT/1.00/
//-----------------------------------------------------------------------------
#endregion Copyright (c) 2026 Technosoftware GmbH. All rights reserved

#region Using Directives
using Opc.Ua;
#endregion Using Directives

namespace Technosoftware.UaServer
{
    /// <summary>
    /// An event queued for a monitored item: the event fields sent to the client and the
    /// event instance they were selected from.
    /// </summary>
    /// <remarks>
    /// Since the OPC Foundation stack 2.0.3 <see cref="EventFieldList"/> is a value type
    /// without a <c>Handle</c> property, so the handle travels with the fields until they
    /// are published. The handle is never sent to the client.
    /// </remarks>
    public readonly struct QueuedEvent
    {
        /// <summary>
        /// Creates a queued event.
        /// </summary>
        /// <param name="fields">The event fields sent to the client.</param>
        /// <param name="handle">The event instance the fields were selected from, if any.</param>
        public QueuedEvent(EventFieldList fields, object handle = null)
        {
            Fields = fields;
            Handle = handle;
        }

        /// <summary>
        /// Queues event fields without an event instance, e.g. restored from a durable queue.
        /// </summary>
        /// <param name="fields">The event fields sent to the client.</param>
        public static implicit operator QueuedEvent(EventFieldList fields)
        {
            return new QueuedEvent(fields);
        }

        /// <summary>
        /// Queues event fields without an event instance.
        /// </summary>
        /// <param name="fields">The event fields sent to the client.</param>
        public static QueuedEvent FromEventFieldList(EventFieldList fields)
        {
            return new QueuedEvent(fields);
        }

        /// <summary>
        /// The event fields sent to the client.
        /// </summary>
        public EventFieldList Fields { get; }

        /// <summary>
        /// The event instance the fields were selected from, used to detect an event
        /// reported twice. <c>null</c> for an event restored from a durable queue.
        /// </summary>
        public object Handle { get; }

        /// <summary>
        /// The client handle of the monitored item the event is queued for.
        /// </summary>
        public uint ClientHandle => Fields.ClientHandle;

        /// <summary>
        /// The event field values.
        /// </summary>
        public ArrayOf<Variant> EventFields => Fields.EventFields;
    }
}
