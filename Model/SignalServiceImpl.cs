using Grpc.Core;

namespace SignalBackend.Model; 
public class SignalServiceImpl : SignalService.SignalServiceBase {

    public override async Task StreamSignal(StreamRequest request,
        IServerStreamWriter<SignalSample> responseStream,
        ServerCallContext context) {
   
        var rnd = new Random();

        while(!context.CancellationToken.IsCancellationRequested) {
        
            var sample = new SignalSample {

                Value = Math.Sin(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0) + rnd.NextDouble() * 0.5,
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };

            await responseStream.WriteAsync(sample);
            await Task.Delay(1000);
        }  

    }
}
