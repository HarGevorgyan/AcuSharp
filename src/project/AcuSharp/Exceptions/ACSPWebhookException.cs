namespace AcuSharp.Exceptions
{
    /// <summary>
    /// Exception thrown by the ACSP webhook pipeline to signal an HTTP status code and message
    /// that should be returned to the sender.
    /// </summary>
    [Serializable]
    public class ACSPWebhookException : Exception
    {
        /// <summary>
        /// When thrown, this status code will be returned to the caller.
        /// </summary>
        public int? StatusCode { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ACSPWebhookException"/> class
        /// with an optional error message and status code.
        /// </summary>
        /// <param name="message">
        /// The error message that explains the reason for the exception.  
        /// If null, the <see cref="Exception.Message"/> property will be empty.
        /// </param>
        /// <param name="statusCode">
        /// The HTTP status code that should be returned to the sender.  
        /// If null then 500 will be used as the default status code.
        /// </param>
        public ACSPWebhookException(string message = null, int? statusCode = null)
            : base(message)
        {
            StatusCode = statusCode ?? 500;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ACSPWebhookException"/> class
        /// with a specified error message, status code, and a reference to the inner exception
        /// that is the cause of this exception.
        /// </summary>
        /// <param name="message">
        /// The error message that explains the reason for the exception.
        /// </param>
        /// <param name="statusCode">
        /// The HTTP status code that should be returned to the sender.
        /// </param>
        /// <param name="innerException">
        /// The exception that is the cause of the current exception, or a null reference  
        /// if no inner exception is specified.
        /// </param>
        public ACSPWebhookException(string message, int? statusCode, Exception innerException)
            : base(message, innerException)
        {
            StatusCode = statusCode ?? 500;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ACSPWebhookException"/> class with serialized data.
        /// This constructor is used during deserialization to rehydrate the exception object.
        /// </summary>
        /// <param name="info">
        /// The <see cref="SerializationInfo"/> that holds the serialized object data about the exception being thrown.
        /// </param>
        /// <param name="context">
        /// The <see cref="StreamingContext"/> that contains contextual information about the source or destination.
        /// </param>
        protected ACSPWebhookException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            StatusCode = (int?)info.GetValue(nameof(StatusCode), typeof(int?));
        }

        /// <summary>
        /// When overridden in a derived class, sets the <see cref="SerializationInfo"/> 
        /// with information about the exception. 
        /// </summary>
        /// <param name="info">
        /// The <see cref="SerializationInfo"/> that holds the serialized object data about the exception being thrown.
        /// </param>
        /// <param name="context">
        /// The <see cref="StreamingContext"/> that contains contextual information about the source or destination.
        /// </param>
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);
            info.AddValue(nameof(StatusCode), StatusCode, typeof(int?));
        }

        /// <summary>
        /// Returns the response to the webhook sender with the specified status code and message.
        /// </summary>
        /// <param name="context"></param>
        public virtual void ReturnResponse(WebhookContext context)
        {
            context.Response.StatusCode = StatusCode ?? 500;
            byte[] body = Encoding.UTF8.GetBytes(Message);
            context.Response.Body.Write(body, 0, body.Length);
        }
    }

}
