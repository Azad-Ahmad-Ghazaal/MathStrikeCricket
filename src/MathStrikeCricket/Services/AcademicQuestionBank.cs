using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>
/// Offline bank of 200 FSc Pre-Engineering level MCQs:
/// 50 Mathematics concepts, 50 Mathematics numericals,
/// 50 Physics concepts and 50 Physics numericals.
/// Questions are shuffled without repetition until the complete bank is used.
/// </summary>
public sealed class AcademicQuestionBank
{
    private readonly List<MathQuestion> _questions;
    private readonly Random _random;
    private readonly HashSet<string> _used = [];

    public int TotalQuestions => _questions.Count;
    public int UsedQuestions => _used.Count;
    public int RemainingQuestions => TotalQuestions - UsedQuestions;

    public AcademicQuestionBank(Random? random = null)
    {
        _random = random ?? Random.Shared;
        _questions = BuildQuestions();
        if (_questions.Count != 200)
            throw new InvalidOperationException($"Question bank must contain exactly 200 questions; found {_questions.Count}.");
        Shuffle(_questions);
    }

    public MathQuestion? GetNextQuestion(DifficultyLevel gameDifficulty)
    {
        // Easy uses foundational questions, Expert uses advanced questions, and Hard mixes both.
        bool IsAllowed(MathQuestion question) => gameDifficulty switch
        {
            DifficultyLevel.Easy => question.Difficulty == QuestionDifficulty.Basic,
            DifficultyLevel.Expert => question.Difficulty == QuestionDifficulty.Advanced,
            _ => true
        };

        List<MathQuestion> eligible = _questions.Where(IsAllowed).ToList();
        if (eligible.All(q => _used.Contains(q.Id)))
        {
            foreach (MathQuestion question in eligible)
                _used.Remove(question.Id);
            Shuffle(eligible);
        }

        MathQuestion? next = eligible.FirstOrDefault(q => !_used.Contains(q.Id));
        if (next is not null) _used.Add(next.Id);
        return next;
    }

    private List<MathQuestion> BuildQuestions()
    {
        var result = new List<MathQuestion>(200);
        int id = 0;
        void Add(string prompt, string a, string b, string c, string d, int correct,
            MathSubject subject, QuestionDifficulty difficulty)
        {
            // Every cricket scoring category is represented equally in the shuffled bank.
            QuestionShotType shot = (id % 4) switch
            {
                0 => QuestionShotType.Single,
                1 => QuestionShotType.Double,
                2 => QuestionShotType.Four,
                _ => QuestionShotType.Six
            };
            result.Add(new MathQuestion
            {
                Id = $"ACADEMIC-{++id:000}",
                Prompt = prompt,
                Options = new[] { a, b, c, d },
                CorrectOptionIndex = correct,
                Subject = subject,
                Difficulty = difficulty,
                ShotType = shot
            });
        }

        // Mathematics: 50 conceptual MCQs.
        string[][] mathConcepts =
        [
            ["What is the degree of a non-zero constant polynomial?", "0", "1", "2", "Undefined", "0"],
            ["Which property states a(b + c) = ab + ac?", "Commutative", "Distributive", "Associative", "Identity", "1"],
            ["The solutions of a quadratic equation are called its:", "Factors only", "Roots", "Coefficients", "Powers", "1"],
            ["What is the discriminant of ax² + bx + c = 0?", "b² + 4ac", "b² - 4ac", "a² - 4bc", "2a - b", "1"],
            ["If the discriminant is negative, the quadratic has:", "Two distinct real roots", "One real root", "No real roots", "Two equal roots", "2"],
            ["The graph of a linear function is a:", "Circle", "Straight line", "Parabola", "Hyperbola", "1"],
            ["The slope of a horizontal line is:", "1", "Undefined", "0", "-1", "2"],
            ["Parallel non-vertical lines have:", "Different slopes", "Equal slopes", "Product of slopes -1", "Zero intercepts", "1"],
            ["The distance formula comes from which theorem?", "Pythagorean theorem", "Binomial theorem", "Remainder theorem", "Factor theorem", "0"],
            ["The midpoint of a line segment divides it in ratio:", "1:2", "2:1", "1:1", "3:1", "2"],
            ["sin θ is equal to:", "Adjacent/Hypotenuse", "Opposite/Hypotenuse", "Opposite/Adjacent", "Hypotenuse/Opposite", "1"],
            ["cos θ is equal to:", "Adjacent/Hypotenuse", "Opposite/Hypotenuse", "Opposite/Adjacent", "Hypotenuse/Adjacent", "0"],
            ["tan θ is equal to:", "cos θ/sin θ", "sin θ/cos θ", "1/sin θ", "1/cos θ", "1"],
            ["The fundamental identity is:", "sin²θ + cos²θ = 1", "sin θ + cos θ = 1", "tan²θ + 1 = 0", "sin²θ - cos²θ = 1", "0"],
            ["The value of sin 30° is:", "1", "√3/2", "1/2", "0", "2"],
            ["The value of cos 60° is:", "0", "1/2", "√3/2", "1", "1"],
            ["The value of tan 45° is:", "0", "√3", "1", "Undefined", "2"],
            ["A radian is defined using:", "Arc length/radius", "Diameter/radius", "Area/radius", "Radius/arc length", "0"],
            ["The period of sin x is:", "π", "2π", "π/2", "4π", "1"],
            ["The domain of √x over real numbers is:", "x < 0", "x ≤ 0", "x ≥ 0", "All real numbers", "2"],
            ["A function is one-to-one when:", "Every input has many outputs", "Distinct inputs have distinct outputs", "All outputs are zero", "Domain equals range", "1"],
            ["The inverse of a function reverses:", "Addition only", "The input-output mapping", "The domain only", "The graph's scale", "1"],
            ["The derivative represents instantaneous:", "Area", "Rate of change", "Volume", "Average value only", "1"],
            ["The derivative of a constant is:", "1", "The constant", "0", "Undefined", "2"],
            ["The integral is commonly interpreted as:", "Accumulated area", "Gradient only", "A root", "A limit only", "0"],
            ["A matrix with equal numbers of rows and columns is:", "Row matrix", "Column matrix", "Square matrix", "Zero matrix", "2"],
            ["The determinant of a matrix is a:", "Vector", "Scalar", "Matrix of same order", "Polynomial only", "1"],
            ["Two events are mutually exclusive if they:", "Always occur together", "Cannot occur together", "Are independent", "Have equal probability", "1"],
            ["The probability of a certain event is:", "0", "1/2", "1", "Undefined", "2"],
            ["The sum of probabilities of all outcomes in a sample space is:", "0", "1", "2", "Depends on sample size", "1"],
            ["The arithmetic mean is:", "Largest value", "Middle value only", "Sum divided by count", "Most frequent value", "2"],
            ["The median is the:", "Most frequent observation", "Middle ordered observation", "Arithmetic mean", "Range", "1"],
            ["The mode is the:", "Most frequent value", "Smallest value", "Middle value", "Sum of values", "0"],
            ["The slope-intercept form is:", "y = mx + c", "ax² + bx + c", "x² + y² = r²", "y = x³", "0"],
            ["The equation x² + y² = r² represents a:", "Line", "Circle centered at origin", "Parabola", "Ellipse with unequal axes", "1"],
            ["A polynomial of degree 3 is called:", "Linear", "Quadratic", "Cubic", "Quartic", "2"],
            ["The remainder theorem evaluates a polynomial at:", "x = 0 only", "A specified root candidate", "Its derivative", "Its maximum point", "1"],
            ["The binomial theorem expands powers of:", "A sum of two terms", "A determinant", "A logarithm", "A trigonometric ratio", "0"],
            ["logₐ(1) equals:", "1", "a", "0", "Undefined", "2"],
            ["For a > 0 and a ≠ 1, logₐ(a) equals:", "0", "1", "a²", "-1", "1"],
            ["The absolute value of a real number is its:", "Signed value", "Distance from zero", "Square", "Reciprocal", "1"],
            ["A sequence with a constant difference is:", "Geometric", "Arithmetic", "Harmonic", "Random", "1"],
            ["A geometric sequence has a constant:", "Difference", "Ratio", "Sum", "Square", "1"],
            ["The sum of angles in a triangle is:", "90°", "180°", "270°", "360°", "1"],
            ["The interior angle sum of a quadrilateral is:", "180°", "270°", "360°", "540°", "2"],
            ["The radius is:", "Twice the diameter", "Half the diameter", "Equal to circumference", "The chord length always", "1"],
            ["A tangent to a circle is perpendicular to the radius at:", "The centre", "The point of contact", "Any point outside", "Both endpoints", "1"],
            ["The area of a triangle is:", "Base × height", "½ × base × height", "2 × base × height", "πr²", "1"],
            ["The number of radians in a full revolution is:", "π", "2π", "π/2", "360", "1"],
            ["The limit of a function describes its value:", "Only at infinity", "As input approaches a point", "At every integer", "Only when input is zero", "1"]
        ];
        foreach (var q in mathConcepts)
            Add(q[0], q[1], q[2], q[3], q[4], int.Parse(q[5]), MathSubject.Mathematics,
                result.Count % 3 == 0 ? QuestionDifficulty.Advanced : QuestionDifficulty.Basic);

        // Physics: 50 conceptual MCQs.
        string[][] physicsConcepts =
        [
            ["The SI unit of force is:", "Joule", "Newton", "Watt", "Pascal", "1"],
            ["The SI unit of work is:", "Newton", "Joule", "Watt", "Ampere", "1"],
            ["The SI unit of power is:", "Joule", "Newton", "Watt", "Volt", "2"],
            ["Velocity is a:", "Scalar", "Vector", "Dimensionless quantity", "Constant always", "1"],
            ["Speed is defined as:", "Displacement/time", "Distance/time", "Change in velocity/time", "Force/mass", "1"],
            ["Acceleration is the rate of change of:", "Distance", "Displacement", "Velocity", "Momentum", "2"],
            ["Newton's first law is also called the law of:", "Momentum", "Inertia", "Action-reaction", "Gravitation", "1"],
            ["Newton's second law gives:", "F = ma", "F = mv", "P = mv²", "W = mg", "0"],
            ["For every action there is an equal and opposite:", "Velocity", "Acceleration", "Reaction", "Displacement", "2"],
            ["Momentum is the product of:", "Mass and velocity", "Mass and acceleration", "Force and time squared", "Weight and distance", "0"],
            ["Impulse equals change in:", "Energy", "Momentum", "Power", "Displacement", "1"],
            ["The weight of a body is:", "Its mass", "Gravitational force on it", "Its density", "Its volume", "1"],
            ["Mass is measured in:", "Newton", "Kilogram", "Joule", "Pascal", "1"],
            ["The acceleration due to gravity near Earth's surface is approximately:", "4.9 m/s²", "9.8 m/s²", "98 m/s²", "zero", "1"],
            ["Work is zero when force is perpendicular to:", "Mass", "Displacement", "Time", "Velocity always", "1"],
            ["Kinetic energy depends on:", "Mass and speed squared", "Mass only", "Height only", "Time only", "0"],
            ["Gravitational potential energy near Earth is:", "½mv²", "mgh", "F/t", "mv", "1"],
            ["Energy can neither be created nor destroyed; this is:", "Newton's law", "Conservation of energy", "Ohm's law", "Hooke's law", "1"],
            ["The SI unit of pressure is:", "Pascal", "Joule", "Tesla", "Coulomb", "0"],
            ["Pressure is force per unit:", "Mass", "Area", "Volume", "Time", "1"],
            ["Density is mass per unit:", "Area", "Length", "Volume", "Time", "2"],
            ["The SI unit of frequency is:", "Metre", "Hertz", "Second", "Decibel", "1"],
            ["A wave transfers:", "Matter permanently", "Energy", "Electric charge always", "Mass from source to receiver", "1"],
            ["Sound waves in air are:", "Transverse", "Longitudinal", "Electromagnetic", "Stationary only", "1"],
            ["Light is an:", "Mechanical wave", "Electromagnetic wave", "Sound wave", "Longitudinal wave in air", "1"],
            ["The speed of light in vacuum is approximately:", "3 × 10⁶ m/s", "3 × 10⁸ m/s", "3 × 10¹⁰ m/s", "300 m/s", "1"],
            ["The bending of light as it changes medium is:", "Reflection", "Refraction", "Diffraction", "Polarization", "1"],
            ["The bouncing back of light from a surface is:", "Refraction", "Reflection", "Interference", "Dispersion", "1"],
            ["Ohm's law is:", "V = IR", "P = VI²", "F = ma", "Q = It²", "0"],
            ["The SI unit of electric current is:", "Volt", "Ohm", "Ampere", "Coulomb", "2"],
            ["Potential difference is measured in:", "Ampere", "Volt", "Ohm", "Watt", "1"],
            ["Electrical resistance is measured in:", "Ohm", "Volt", "Coulomb", "Farad", "0"],
            ["Like electric charges:", "Attract", "Repel", "Have no interaction", "Become neutral", "1"],
            ["The charge of an electron is:", "Positive", "Negative", "Zero", "Variable positive", "1"],
            ["A capacitor stores energy in an:", "Electric field", "Magnetic pole", "Mechanical spring", "Sound wave", "0"],
            ["A magnetic field is produced by:", "Stationary mass only", "Electric current", "Temperature alone", "Pressure", "1"],
            ["The SI unit of magnetic flux density is:", "Tesla", "Weber", "Henry", "Farad", "0"],
            ["Electromagnetic induction is associated with changing:", "Resistance only", "Magnetic flux", "Mass", "Temperature only", "1"],
            ["A transformer works on:", "Electromagnetic induction", "Electrolysis", "Photoelectric effect", "Nuclear fission", "0"],
            ["A step-up transformer increases:", "Current only", "Voltage", "Frequency", "Power without loss", "1"],
            ["The time period is the reciprocal of:", "Amplitude", "Frequency", "Wavelength", "Speed", "1"],
            ["In simple harmonic motion, acceleration is directed:", "Away from equilibrium", "Towards equilibrium", "Along velocity always", "At right angles always", "1"],
            ["The amplitude of a wave is its maximum:", "Frequency", "Displacement from equilibrium", "Wavelength", "Speed", "1"],
            ["The unit of temperature in SI is:", "Celsius", "Kelvin", "Fahrenheit", "Joule", "1"],
            ["Heat naturally flows from:", "Cold to hot", "Hot to cold", "Low mass to high mass", "Low pressure to high pressure only", "1"],
            ["Specific heat capacity is energy needed to raise unit mass by:", "1 K", "10 K", "100 K", "1 Pa", "0"],
            ["The first law of thermodynamics expresses conservation of:", "Charge", "Energy", "Momentum only", "Mass density", "1"],
            ["The nucleus of an atom contains:", "Electrons only", "Protons and neutrons", "Neutrons and electrons", "Photons", "1"],
            ["An isotope has the same number of:", "Neutrons", "Protons", "Nucleons", "Electrons and neutrons", "1"],
            ["The photoelectric effect supports the:", "Wave-only model of light", "Particle nature of light", "Sound nature of light", "Mechanical nature of light", "1"]
        ];
        foreach (var q in physicsConcepts)
            Add(q[0], q[1], q[2], q[3], q[4], int.Parse(q[5]), MathSubject.Physics,
                result.Count % 3 == 0 ? QuestionDifficulty.Advanced : QuestionDifficulty.Basic);

        // 50 mathematics numericals: five values for each of ten FSc-level skills.
        int[] values = [2, 3, 4, 5, 6];
        foreach (int n in values)
        {
            Add($"Solve: {n}x = {n * 7}.", "5", "6", "7", "8", 2, MathSubject.Algebra, QuestionDifficulty.Basic);
            Add($"Evaluate: ({n + 2})² - {n * n}.", (4 * n + 4).ToString(), (2 * n + 4).ToString(), (n + 4).ToString(), (n * n + 4).ToString(), 0, MathSubject.Algebra, QuestionDifficulty.Basic);
            Add($"If f(x) = x² + {n}, find f(2).", (n + 2).ToString(), (n + 4).ToString(), (n + 6).ToString(), (n + 8).ToString(), 1, MathSubject.Mathematics12, QuestionDifficulty.Basic);
            Add($"Find the derivative of {n}x².", $"{n}x", $"{2 * n}x", $"{n}x²", $"{2 * n}", 1, MathSubject.Mathematics12, QuestionDifficulty.Advanced);
            Add($"Find the area of a triangle with base {n * 2} cm and height 5 cm.", (n * 5).ToString() + " cm²", (n * 10).ToString() + " cm²", (n * 2).ToString() + " cm²", (n * 5 + 5).ToString() + " cm²", 0, MathSubject.Mathematics11, QuestionDifficulty.Basic);
            Add($"Convert {n * 30}° into radians.", $"{n}π/6", $"{n}π/3", $"{n}π/2", $"{n}π", 0, MathSubject.Trigonometry, QuestionDifficulty.Advanced);
            Add($"Evaluate sin({n * 30}°) using standard angles.", "0", "1/2", "√3/2", "1", n == 2 ? 2 : n == 3 ? 3 : n == 1 ? 1 : n == 4 ? 2 : 1, MathSubject.Trigonometry, QuestionDifficulty.Advanced);
            Add($"A car travels {n * 12} km in {n * 2} hours. Its average speed is:", "4 km/h", "6 km/h", "8 km/h", "12 km/h", 1, MathSubject.Mathematics11, QuestionDifficulty.Basic);
            Add($"Find the mean of {n}, {n + 2}, and {n + 4}.", (n + 1).ToString(), (n + 2).ToString(), (n + 3).ToString(), (n + 4).ToString(), 1, MathSubject.Mathematics11, QuestionDifficulty.Basic);
            Add($"If tan θ = 1 and θ is acute, θ equals:", "30°", "45°", "60°", "90°", 1, MathSubject.Trigonometry, QuestionDifficulty.Basic);
        }

        // 50 physics numericals: five variants for ten core formula applications.
        foreach (int n in values)
        {
            Add($"A {n} kg object accelerates at 3 m/s². Find the net force.", $"{n * 2} N", $"{n * 3} N", $"{n * 4} N", $"{n + 3} N", 1, MathSubject.PhysicsNumericals, QuestionDifficulty.Basic);
            Add($"A body moves at {n * 4} m/s for 5 s. Find its displacement at constant velocity.", $"{n * 10} m", $"{n * 15} m", $"{n * 20} m", $"{n * 25} m", 2, MathSubject.PhysicsNumericals, QuestionDifficulty.Basic);
            Add($"Find the momentum of a {n} kg body moving at 4 m/s.", $"{n * 2} kg·m/s", $"{n * 4} kg·m/s", $"{n * 6} kg·m/s", $"{n * 8} kg·m/s", 1, MathSubject.PhysicsNumericals, QuestionDifficulty.Basic);
            Add($"A force of 10 N moves an object {n} m in its direction. Work done is:", $"{n * 5} J", $"{n * 10} J", $"{n * 15} J", $"{n * 20} J", 1, MathSubject.PhysicsNumericals, QuestionDifficulty.Basic);
            Add($"A {n} kg object is lifted 2 m. Take g = 10 m/s². Gain in potential energy:", $"{n * 10} J", $"{n * 15} J", $"{n * 20} J", $"{n * 25} J", 2, MathSubject.PhysicsNumericals, QuestionDifficulty.Basic);
            Add($"A device uses 12 V and {n} A. Find its electrical power.", $"{n * 6} W", $"{n * 12} W", $"{n * 18} W", $"{n * 24} W", 1, MathSubject.PhysicsNumericals, QuestionDifficulty.Basic);
            Add($"A 6 Ω resistor carries {n} A. Find the voltage across it.", $"{n * 3} V", $"{n * 6} V", $"{n * 9} V", $"{n * 12} V", 1, MathSubject.PhysicsNumericals, QuestionDifficulty.Basic);
            Add($"A wave has frequency {n * 2} Hz. Find its time period.", $"{(1.0 / (n * 2)):0.###} s", $"{(1.0 / n):0.###} s", $"{(2.0 / n):0.###} s", $"{(n * 2)} s", 0, MathSubject.PhysicsNumericals, QuestionDifficulty.Advanced);
            Add($"A 2 kg body has speed {n * 2} m/s. Its kinetic energy is:", $"{n * n} J", $"{2 * n * n} J", $"{4 * n * n} J", $"{n * n * 2 + 2} J", 2, MathSubject.PhysicsNumericals, QuestionDifficulty.Advanced);
            Add($"A machine does {n * 100} J of work in 10 s. Its power is:", $"{n * 5} W", $"{n * 10} W", $"{n * 15} W", $"{n * 20} W", 1, MathSubject.PhysicsNumericals, QuestionDifficulty.Basic);
        }

        return result;
    }

    private void Shuffle(List<MathQuestion> questions)
    {
        for (int i = questions.Count - 1; i > 0; i--)
        {
            int j = _random.Next(i + 1);
            (questions[i], questions[j]) = (questions[j], questions[i]);
        }
    }
}
