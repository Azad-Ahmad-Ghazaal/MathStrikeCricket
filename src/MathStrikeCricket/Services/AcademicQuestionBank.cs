using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>
/// Offline bank of 400 FSc Pre-Engineering level MCQs:
/// 50 Mathematics concepts, 50 Mathematics numericals, 100 Algebra and 100 Basic Mathematics questions,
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
        if (_questions.Count != 400)
            throw new InvalidOperationException($"Question bank must contain exactly 400 questions; found {_questions.Count}.");
        Shuffle(_questions);
    }

    public MathQuestion? GetNextQuestion(DifficultyLevel gameDifficulty, bool bowlingChallenge = false, bool latePressure = false)
    {
        // Bowling and late-pressure phases use fewer, harder questions.
        // Batting follows the selected match difficulty and keeps a broader mix.
        bool IsAllowed(MathQuestion question) => bowlingChallenge || latePressure
            ? question.Difficulty == QuestionDifficulty.Advanced
            : gameDifficulty switch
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
        var result = new List<MathQuestion>(400);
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


        // 100 additional Algebra MCQs: 50 concepts and 50 worked numerical problems.
        string[][] algebraConcepts =
        [
            ["What is the coefficient of x in 7x - 4?", "7", "-4", "x", "3", "0"],
            ["What is the constant term in 5x² + 3x - 9?", "5", "3", "-9", "0", "2"],
            ["Which expression is a monomial?", "x + 2", "3xy", "a - b", "x² + x", "1"],
            ["Which expression is a binomial?", "x", "x² + 1", "x² + x + 1", "5xyz", "1"],
            ["What is the degree of 4x³ + 2x² - 1?", "1", "2", "3", "4", "2"],
            ["What is the common factor of 6x and 9?", "2", "3", "6x", "9x", "1"],
            ["Which is a factorization of x² - 9?", "(x - 9)(x + 1)", "(x - 3)(x + 3)", "(x - 3)²", "x(x - 9)", "1"],
            ["The identity (a + b)² equals:", "a² + b²", "a² + 2ab + b²", "a² - 2ab + b²", "a² - b²", "1"],
            ["The identity (a - b)² equals:", "a² - 2ab + b²", "a² + 2ab + b²", "a² - b²", "a² + b²", "0"],
            ["The product (a + b)(a - b) is:", "a² + b²", "a² - b²", "a² - 2ab", "b² - a²", "1"],
            ["A root of a polynomial makes its value:", "One", "Zero", "Undefined", "Negative", "1"],
            ["A linear equation in one variable has highest power:", "0", "1", "2", "3", "1"],
            ["If two equations have the same solution set, they are:", "Equivalent", "Parallel", "Inconsistent", "Quadratic", "0"],
            ["An equation with no solution is called:", "Identity", "Inconsistent", "Linear", "Equivalent", "1"],
            ["An equation true for every allowed value is an:", "Identity", "Contradiction", "Inequality", "Expression", "0"],
            ["The sign ≥ means:", "Greater than only", "Less than or equal", "Greater than or equal", "Not equal", "2"],
            ["When multiplying an inequality by a negative number, its sign:", "Stays same", "Reverses", "Becomes equal", "Disappears", "1"],
            ["The solution of |x| = 5 is:", "x = 5 only", "x = -5 only", "x = ±5", "No solution", "2"],
            ["The graph of y = x² is a:", "Straight line", "Parabola", "Circle", "Hyperbola", "1"],
            ["The axis of symmetry of y = x² is:", "x-axis", "y-axis", "y = x", "y = 1", "1"],
            ["In y = mx + c, m represents the:", "Intercept", "Slope", "Root", "Degree", "1"],
            ["In y = mx + c, c represents the:", "Slope", "Constant y-intercept", "Root", "Gradient squared", "1"],
            ["The roots of x² - 5x + 6 = 0 are:", "1 and 6", "2 and 3", "-2 and -3", "5 and 6", "1"],
            ["The sum of roots of ax² + bx + c = 0 is:", "c/a", "-b/a", "b/a", "-c/a", "1"],
            ["The product of roots of ax² + bx + c = 0 is:", "-b/a", "b/a", "c/a", "-c/a", "2"],
            ["If the discriminant is zero, roots are:", "Complex", "Real and equal", "Real and unequal", "Always zero", "1"],
            ["A simultaneous equation contains:", "One equation only", "Two or more equations solved together", "Only inequalities", "No variables", "1"],
            ["The substitution method solves equations by:", "Graphing only", "Replacing a variable using an equivalent expression", "Differentiation", "Taking a square root always", "1"],
            ["The elimination method aims to:", "Remove a variable", "Add a new variable", "Increase the degree", "Find a derivative", "0"],
            ["A rational expression has a denominator that cannot be:", "Positive", "Zero", "A fraction", "A variable", "1"],
            ["The reciprocal of x (x ≠ 0) is:", "x²", "-x", "1/x", "1 - x", "2"],
            ["An exponent of zero gives, for a nonzero base:", "Zero", "One", "The base", "Undefined", "1"],
            ["A negative exponent indicates:", "A negative number", "A reciprocal power", "A square root", "A zero result", "1"],
            ["When multiplying powers with the same base, exponents are:", "Subtracted", "Added", "Multiplied", "Divided", "1"],
            ["When dividing powers with the same nonzero base, exponents are:", "Added", "Subtracted", "Squared", "Unchanged always", "1"],
            ["(xᵃ)ᵇ is equal to:", "xᵃ⁺ᵇ", "xᵃ⁻ᵇ", "xᵃᵇ", "xᵃ/ᵇ", "2"],
            ["The factor theorem states that (x - a) is a factor if:", "f(a) = 0", "f(0) = a", "f(a) = 1", "f(-a) = a", "0"],
            ["The remainder when f(x) is divided by (x - a) is:", "f(0)", "f(a)", "f(-a)", "Zero always", "1"],
            ["A cubic polynomial can have at most how many real roots?", "1", "2", "3", "4", "2"],
            ["The graph of a quadratic function can open:", "Upward or downward", "Only upward", "Only downward", "Sideways always", "0"],
            ["Completing the square rewrites a quadratic into:", "Vertex form", "A linear equation", "A constant", "A cubic form", "0"],
            ["The solution set of x > 3 includes:", "3", "Numbers greater than 3", "Numbers less than 3", "Only integers", "1"],
            ["The union of two sets contains elements in:", "Both sets only", "Either set or both", "Neither set", "The smaller set only", "1"],
            ["The intersection of two sets contains elements:", "In either set", "Common to both sets", "Outside both sets", "Only in the first set", "1"],
            ["A relation is a function if each input has:", "Exactly one output", "At least two outputs", "No output", "Infinite outputs", "0"],
            ["The domain of a function is the set of:", "Possible outputs", "Allowed inputs", "Maximum values", "Roots only", "1"],
            ["The range of a function is the set of:", "Allowed inputs", "Actual outputs", "All integers always", "Coefficients", "1"],
            ["If f(x) = 2x, then f is:", "A constant function", "A linear function", "A quadratic function", "A cubic function", "1"],
            ["The inverse operation of squaring a nonnegative number is:", "Cubing", "Square root", "Adding one", "Reciprocal", "1"],
            ["A variable is a symbol representing:", "A fixed unit only", "A value that may vary", "A multiplication sign", "An equation only", "1"]
        ];
        foreach (var q in algebraConcepts)
            Add(q[0], q[1], q[2], q[3], q[4], int.Parse(q[5]), MathSubject.Algebra,
                result.Count % 2 == 0 ? QuestionDifficulty.Basic : QuestionDifficulty.Advanced);

        // 50 Algebra numericals. Each value produces ten distinct equation/factor/exponent tasks.
        foreach (int n in values)
        {
            Add($"Solve for x: x + {n} = {n + 8}.", "6", "7", "8", "9", 2, MathSubject.Algebra, QuestionDifficulty.Basic);
            Add($"Solve for x: {n}x = {n * 6}.", "4", "5", "6", "7", 2, MathSubject.Algebra, QuestionDifficulty.Basic);
            Add($"If 2x + {n} = {n + 10}, find x.", "3", "4", "5", "6", 2, MathSubject.Algebra, QuestionDifficulty.Basic);
            Add($"Expand: (x + {n})². What is the coefficient of x?", $"{n}", $"{2 * n}", $"{n * n}", "2", 1, MathSubject.Algebra, QuestionDifficulty.Advanced);
            Add($"Evaluate x² - {n}x for x = {n + 2}.", $"{2 * n + 3}", $"{2 * n + 4}", $"{2 * n + 6}", $"{2 * n + 2}", 1, MathSubject.Algebra, QuestionDifficulty.Advanced);
            Add($"Factorize x² - {n * n}.", $"(x - {n})(x + {n})", $"(x - {n})²", $"x(x - {n})", $"(x + {n})²", 0, MathSubject.Algebra, QuestionDifficulty.Advanced);
            Add($"If y = 3x + {n}, find y when x = 2.", $"{n + 3}", $"{n + 6}", $"{n + 9}", $"{n + 12}", 1, MathSubject.Algebra, QuestionDifficulty.Basic);
            Add($"Simplify: x^{n} × x².", $"x^{n}", $"x^{n + 2}", $"x^{n * 2}", $"x²", 1, MathSubject.Algebra, QuestionDifficulty.Advanced);
            Add($"Simplify: x^{n + 3} ÷ x³ (x ≠ 0).", $"x^{n}", $"x^{n + 6}", $"x³", $"x^{n + 3}", 0, MathSubject.Algebra, QuestionDifficulty.Advanced);
            Add($"Solve: x - {n} = 4.", $"{n - 4}", $"{n + 2}", $"{n + 4}", $"{4 - n}", 2, MathSubject.Algebra, QuestionDifficulty.Basic);
        }

        // 100 Basic Mathematics MCQs: 50 everyday/core concepts and 50 numericals.
        string[][] basicMathConcepts =
        [
            ["A prime number has exactly how many positive factors?", "One", "Two", "Three", "Four", "1"],
            ["Which is the only even prime number?", "0", "2", "4", "6", "1"],
            ["The smallest positive whole number is:", "0", "1", "2", "-1", "1"],
            ["The absolute value of -12 is:", "-12", "0", "12", "24", "2"],
            ["A fraction with numerator smaller than denominator is:", "Improper", "Proper", "Mixed", "Unit only", "1"],
            ["A denominator of zero makes a fraction:", "Zero", "One", "Undefined", "Negative", "2"],
            ["Two fractions are equivalent when they represent:", "Different values", "The same value", "Only integers", "A zero denominator", "1"],
            ["The reciprocal of 3/4 is:", "3/4", "4/3", "1/4", "3/1", "1"],
            ["A percentage means a quantity per:", "Ten", "Hundred", "Thousand", "Million", "1"],
            ["50% is equal to:", "1/4", "1/2", "1/5", "2/5", "1"],
            ["A ratio compares:", "Two quantities", "Only angles", "A number and zero", "Only fractions", "0"],
            ["A proportion states that two ratios are:", "Added", "Equal", "Subtracted", "Always integers", "1"],
            ["The average of a data set is also called its:", "Mean", "Mode", "Range", "Median only", "0"],
            ["The range of data is:", "Largest + smallest", "Largest - smallest", "Sum/count", "Middle value", "1"],
            ["The mode is useful for finding the:", "Most frequent value", "Total sum", "Smallest value", "Difference", "0"],
            ["A right angle measures:", "45°", "90°", "180°", "360°", "1"],
            ["An acute angle is:", "Less than 90°", "Exactly 90°", "Between 90° and 180°", "Exactly 180°", "0"],
            ["An obtuse angle is:", "Less than 90°", "Exactly 90°", "Between 90° and 180°", "Exactly 360°", "2"],
            ["A straight angle measures:", "90°", "180°", "270°", "360°", "1"],
            ["The perimeter of a shape is its:", "Inside area", "Total boundary length", "Volume", "Diagonal only", "1"],
            ["Area is measured in:", "Linear units", "Square units", "Cubic units", "Seconds", "1"],
            ["Volume is measured in:", "Square units", "Cubic units", "Metres only", "Degrees", "1"],
            ["The circumference of a circle is:", "πr²", "2πr", "πd²", "r²", "1"],
            ["The area of a circle is:", "2πr", "πr²", "πd", "r³", "1"],
            ["A rectangle has opposite sides that are:", "Unequal always", "Equal and parallel", "Perpendicular", "Curved", "1"],
            ["A square has how many lines of symmetry?", "2", "3", "4", "8", "2"],
            ["A triangle with all equal sides is:", "Scalene", "Isosceles", "Equilateral", "Right-angled", "2"],
            ["A triangle with one 90° angle is:", "Acute", "Right-angled", "Obtuse", "Equilateral", "1"],
            ["The longest side of a right triangle is the:", "Base", "Altitude", "Hypotenuse", "Median", "2"],
            ["The Pythagorean theorem is:", "a + b = c", "a² + b² = c²", "a² - b² = c²", "ab = c²", "1"],
            ["A decimal with a finite number of digits is:", "Terminating", "Recurring only", "Irrational", "Undefined", "0"],
            ["A rational number can be written as:", "p/q where q ≠ 0", "A non-ending non-recurring decimal only", "√2 only", "π only", "0"],
            ["Which number is irrational?", "1/2", "0.75", "√2", "4", "2"],
            ["The place value of 5 in 3,542 is:", "5", "50", "500", "5000", "2"],
            ["The LCM is the:", "Greatest common factor", "Least common multiple", "Largest prime", "Sum of factors", "1"],
            ["The HCF is the:", "Highest common factor", "Least common multiple", "Product of numbers", "Smallest prime", "0"],
            ["A unit rate has a second quantity equal to:", "Zero", "One", "Ten", "One hundred", "1"],
            ["Simple interest is calculated on the:", "Principal only", "Interest accumulated only", "Final amount only", "Rate only", "0"],
            ["A discount reduces the:", "Marked price", "Quantity", "Cost price to zero", "Tax rate always", "0"],
            ["Profit occurs when selling price is:", "Less than cost price", "Greater than cost price", "Equal to zero", "Always equal to cost price", "1"],
            ["Loss occurs when selling price is:", "Greater than cost price", "Less than cost price", "Double cost price", "Unrelated to cost price", "1"],
            ["A map scale relates drawing distance to:", "Time", "Actual distance", "Temperature", "Mass", "1"],
            ["The metric prefix kilo means:", "10", "100", "1000", "0.001", "2"],
            ["One kilometre equals:", "10 m", "100 m", "1000 m", "10,000 m", "2"],
            ["One hour contains:", "30 minutes", "60 minutes", "100 minutes", "120 minutes", "1"],
            ["The median of an odd-sized ordered data set is:", "The middle value", "The sum", "The largest value", "The average of all values always", "0"],
            ["A bar chart is commonly used to compare:", "Categories", "Only continuous curves", "Angles only", "Equations", "0"],
            ["A line graph is useful for showing:", "Change over time", "Only parts of a whole", "A single category", "A geometric proof", "0"],
            ["The probability of an impossible event is:", "0", "1/4", "1/2", "1", "0"],
            ["The probability of a certain event is:", "0", "1/4", "1/2", "1", "3"]
        ];
        foreach (var q in basicMathConcepts)
            Add(q[0], q[1], q[2], q[3], q[4], int.Parse(q[5]), MathSubject.Mathematics11,
                result.Count % 2 == 0 ? QuestionDifficulty.Basic : QuestionDifficulty.Advanced);

        // 50 Basic Mathematics numericals across fractions, percentages, geometry and arithmetic.
        foreach (int n in values)
        {
            Add($"Calculate 10% of {n * 100}.", (n * 5).ToString(), (n * 10).ToString(), (n * 15).ToString(), (n * 20).ToString(), 1, MathSubject.Mathematics11, QuestionDifficulty.Basic);
            Add($"Simplify the fraction {n * 2}/{n * 4}.", "1/4", "1/2", "2/3", "3/4", 1, MathSubject.Mathematics11, QuestionDifficulty.Basic);
            Add($"Find the perimeter of a square with side {n} cm.", (n * 4).ToString() + " cm", (n * 3).ToString() + " cm", (n * 2).ToString() + " cm", (n * 4 + 1).ToString() + " cm", 0, MathSubject.Mathematics11, QuestionDifficulty.Basic);
            Add($"Find the area of a rectangle {n} cm long and 3 cm wide.", (n * 3).ToString() + " cm²", (n + 3).ToString() + " cm²", (n * 4).ToString() + " cm²", (n * 5).ToString() + " cm²", 0, MathSubject.Mathematics11, QuestionDifficulty.Basic);
            Add($"Find the mean of {n}, {n + 2}, and {n + 4}.", (n + 1).ToString(), (n + 2).ToString(), (n + 3).ToString(), (n + 4).ToString(), 2, MathSubject.Mathematics11, QuestionDifficulty.Basic);
            Add($"A price of Rs. {n * 100} increases by 10%. What is the new price?", (n * 105).ToString(), (n * 110).ToString(), (n * 120).ToString(), (n * 90).ToString(), 1, MathSubject.Mathematics11, QuestionDifficulty.Basic);
            Add($"Convert {n * 1000} metres into kilometres.", (n * 10).ToString() + " km", (n * 100).ToString() + " km", n.ToString() + " km", (n * 1000).ToString() + " km", 2, MathSubject.Mathematics11, QuestionDifficulty.Basic);
            Add($"Find the simple interest on Rs. {n * 100} at 10% per year for 2 years.", (n * 10).ToString(), (n * 20).ToString(), (n * 30).ToString(), (n * 40).ToString(), 1, MathSubject.Mathematics11, QuestionDifficulty.Advanced);
            Add($"A car covers {n * 60} km in {n * 2} hours. Find its average speed.", "20 km/h", "30 km/h", "40 km/h", "60 km/h", 1, MathSubject.Mathematics11, QuestionDifficulty.Basic);
            Add($"Find the circumference of a circle with radius {n} cm. Use π = 22/7.", (2 * n * 22.0 / 7).ToString("0.##") + " cm", (n * 22.0 / 7).ToString("0.##") + " cm", (n * n * 22.0 / 7).ToString("0.##") + " cm", (4 * n * 22.0 / 7).ToString("0.##") + " cm", 0, MathSubject.Mathematics11, QuestionDifficulty.Advanced);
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
