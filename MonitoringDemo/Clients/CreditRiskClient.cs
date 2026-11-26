namespace MonitoringDemo.Clients;

public class CreditRiskClient(HttpClient httpClient)
{
    public async Task<string> GetRiskScoreAsync(
    int userId,
    bool simulateError)
    {
        var response = await httpClient.GetAsync(
            $"/risk-score?userId={userId}&simulateError={simulateError}");

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }
}
