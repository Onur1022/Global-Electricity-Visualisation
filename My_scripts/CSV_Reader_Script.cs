using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class CSV_Reader_Script : MonoBehaviour
{
    private string csvFilePath = Path.Combine(Application.dataPath, "Global_Electricity_Statistics.csv");

    // The class system to save the value
    public class YearValuePair
    {
        public int Year;
        public float Value;
    }

    public class CountryFeaturesData
    {
        public string CountryName;
        public Dictionary<string, List<YearValuePair>> FeatureData;

        public CountryFeaturesData(string countryName)
        {
            CountryName = countryName;
            FeatureData = new Dictionary<string, List<YearValuePair>>();
        }
    }

    public Dictionary<string, Dictionary<int, (float min, float max)>> featureMinMaxValues = new Dictionary<string, Dictionary<int, (float min, float max)>>();
    public List<CountryFeaturesData> countryDataList = new List<CountryFeaturesData>();

    void Start()
    {
        ReadCSVFile(csvFilePath);
        ProcessCSV(csvFilePath);
    }
    
    
    // Function to save values for countries
    void ReadCSVFile(string filePath)
    {
        if (File.Exists(filePath))
        {
            string[] lines = File.ReadAllLines(filePath);

            // CSV structure is "Country,Features,Region,1980,1981,...,2021"
            // Extract headers from the first line
            string[] headers = lines[0].Split(',');

            // Iterate CSV except the headers
            for (int lineIndex = 1; lineIndex < lines.Length; lineIndex++)
            {
                string[] fields = lines[lineIndex].Split(',');

                string countryName = fields[0];
                
                // Find the CountryFeaturesData object in the list based on the country name
                CountryFeaturesData countryData = countryDataList.Find(c => c.CountryName == countryName);

                // If the CountryFeaturesData object does not exist, create a new one and add it to the list
                if (countryData == null)
                {
                    countryData = new CountryFeaturesData(countryName);
                    countryDataList.Add(countryData);
                }

                // Iterate over each year in the CSV file
                float value;
                int year;
                for (int i = 3; i < headers.Length; i++)
                {
                    string featureName = headers[i];

                    // If the feature name is not present in the CountryFeaturesData, add it to the dictionary
                    if (!countryData.FeatureData.ContainsKey(featureName))
                    {
                        countryData.FeatureData[featureName] = new List<YearValuePair>();
                    }

                    // Exceptions values in the CSV File 
                    if (fields[i] == "--" || fields[i] == "NA" || fields[i] == "ie" || fields[i] == "")
                    {
                        value = -50.0f;
                        year = int.Parse(featureName);
                    }
                    else
                    {
                        value = float.Parse((fields[i].Replace(".", ",")));
                        year = int.Parse(featureName);
                    }

                    // Add a new YearValuePair to the feature data of the current CountryFeaturesData
                    countryData.FeatureData[featureName].Add(new YearValuePair { Year = year, Value = value });
                }
            }
        }
        else
        {
            Debug.LogError("Die angegebene Datei existiert nicht oder der Pfad ist falsch: " + filePath);
        }
    }


    // Function to test saved values
    // Obsolete function
    void DisplayValues()
    {
        if (countryDataList.Count > 0)
        {
            var firstCountry = countryDataList[0];

            Debug.Log($"Displaying values for the first country ({firstCountry.CountryName}):");

            foreach (var featurePair in firstCountry.FeatureData)
            {
                string featureName = featurePair.Key;
                List<YearValuePair> yearValuePairs = featurePair.Value;

                Debug.Log($"Feature: {featureName}");

                foreach (var yearValuePair in yearValuePairs)
                {
                    Debug.Log($"Year: {yearValuePair.Year}, Value: {yearValuePair.Value}");
                }
            }

            Debug.Log(countryDataList.Count);
        }
        else
        {
            Debug.LogWarning("No country data available.");
        }
    }

    // Function to read and write min max values from the csv file
    public void ProcessCSV(string filePath)
    {
        if (File.Exists(filePath))
        {

            string[] lines = File.ReadAllLines(filePath);

            // CSV structure is "Country,Features,Region,1980,1981,...,2021"
            // Extract headers from the first line
            string[] headers = lines[0].Split(',');

            // Iterate over each line in the CSV file (excluding the header)
            for (int lineIndex = 1; lineIndex < lines.Length; lineIndex++)
            {
                // Split current line
                string[] fields = lines[lineIndex].Split(',');

                // Extract country name, region, and features from the fields
                string countryName = fields[0];
                string region = fields[2];
                string features = fields[1];

                // Split the features into individual feature names
                string[] featureNames = features.Split(';');

                // Iterate over years
                for (int i = 3; i < fields.Length; i++)
                {
                    int year = int.Parse(headers[i]);
                    
                    // Iterate over each feature name in the current line
                    for (int featureIndex = 0; featureIndex < featureNames.Length; featureIndex++)
                    {
                        
                        string featureName = featureNames[featureIndex].Trim(); // Trim to remove extra spaces
                        
                        // Check if the feature name dictionary contains the current feature
                        if (!featureMinMaxValues.ContainsKey(featureName))
                        {
                            featureMinMaxValues[featureName] = new Dictionary<int, (float min, float max)>();
                        }
                        
                        // Attempt to parse the numerical value from the CSV field
                        float value;
                        if (float.TryParse(fields[i].Replace(".", ","), out value) && value != -50.0f)
                        {
                            var (min, max) = featureMinMaxValues[featureName].GetValueOrDefault(year, (float.MaxValue, float.MinValue));
                            featureMinMaxValues[featureName][year] = (Mathf.Min(min, value), Mathf.Max(max, value));
                        }
                    }
                }
            }

        }
        else
        {
            Debug.LogError("The specified file does not exist or the path is incorrect: " + filePath);
        }
    }

    // Testing if the right values are saved
    // Obsolete function
    void PrintMinMaxValues(Dictionary<string, Dictionary<int, (float min, float max)>> featureMinMaxValues)
    {
        foreach (var featurePair in featureMinMaxValues)
        {
            string featureName = featurePair.Key;
            Dictionary<int, (float min, float max)> yearMinMaxValues = featurePair.Value;

            foreach (var yearValuePair in yearMinMaxValues)
            {
                int year = yearValuePair.Key;
                var (min, max) = yearValuePair.Value;
            }
        }
    }

    /* Function to get min max values for the year and feature selected 
     * First value is feature name as string, for example: "net generation" 
     * Second value is selected year as a int, for example: 1980
     */
    public (float,float) MinMaxVal(string selectedFeature, int selectedYear)
    {
        if (featureMinMaxValues.ContainsKey(selectedFeature) && featureMinMaxValues[selectedFeature].ContainsKey(selectedYear))
        {
            var (min, max) = featureMinMaxValues[selectedFeature][selectedYear];
            return (min, max);
        }
        else
        {
            //Debug.LogWarning($"No data found for {selectedFeature} in Year {selectedYear}.");
            return (0, 0);
        }
    }

    /* Function to get a spesfici value from a country 
     * First value is the country position in array, it goes alphabetically, for example: 0, for Algeria; 1 for Angola
     * Second value is the year as string, for example: 1980
     * Third value is the index of the feature, for example: "net generation"
     */
    public float GetVal(int countryIndex, int yearI, string mode)
    {
        //Changin mode to int s so we can use it directly in saved class
        string year = yearI.ToString();
        int modeIndex;
        if(mode == "net generation"){modeIndex = 0;}
        else if(mode == "net consumption"){modeIndex = 1;}
        else if(mode == "imports"){modeIndex = 2;}
        else if(mode == "exports"){modeIndex = 3;}
        else if(mode == "net imports"){modeIndex = 4;}
        else if(mode == "installed capacity"){modeIndex = 5;}
        else if(mode == "distribution losses"){modeIndex = 6;}
        else{modeIndex = -1;}

        if (countryIndex >= 0 && countryIndex < countryDataList.Count)
        {
            // Find the CountryFeaturesData for the specified country index
            var countryData = countryDataList[countryIndex];

            if (countryData != null && countryData.FeatureData.ContainsKey(year))
            {
                // Find the list of YearValuePair for the specified feature
                var yearValuePairs = countryData.FeatureData[year];

                if (modeIndex >= 0 && modeIndex < yearValuePairs.Count)
                {
                    // Get the YearValuePair for the specified index within the list and return it
                    var yearValuePair = yearValuePairs[modeIndex];
                    return yearValuePair.Value;
                }
                else
                {
                    Debug.LogWarning($"Invalid year index: {modeIndex} for feature {year} in country index {countryIndex}.");
                }
            }
            else
            {
                Debug.LogWarning($"No data found for feature {year} in country index {countryIndex}.");
            }
        }
        else
        {
            //Debug.LogWarning($"Invalid country index: {countryIndex}");
        }

        return 0.0f;
    }

    // Function to get the all values for a country
    public CountryFeaturesData GetCountryDataAtIndex(int index)
    {
        if (index >= 0 && index < countryDataList.Count)
        {
            return countryDataList[index];
            Debug.Log("Right selection");
        }
        else
        {
            Debug.LogError($"Invalid index: {index}");
            return null;
        }
    }

}
