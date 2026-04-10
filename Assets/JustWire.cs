using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using Random = UnityEngine.Random;
using wawa.Schemas;

public class JustWire : MonoBehaviour
{
    public KMBombInfo BombInfo;
    public KMBombModule BombModule;
    public KMAudio Audio;
    public KMModSettings modSettings;
    public KMSelectable moduleSelect;

    public AudioClip[] Clips;
    public GameObject theModule;
    public GameObject ModuleBacking;
    public GameObject Terminal;
    public GameObject IDC;
    public GameObject SPHERE;
    public GameObject Wire;
    public GameObject innerWire;
    public GameObject Band1;
    public GameObject Band2;
    public GameObject Point;
    public Transform[] statusRotations;
    public Transform[] termiRotations;
    public Material[] colors;
    public Material termiMat;
    public Material grayWireMat;

    public class ModSettingsJSON { public float Seconds = 1f; }

    public GameObject BezierPoints;
    Dictionary<string, Vector3> pd = new Dictionary<string, Vector3>();
    List<int> twennypo = new List<int>();
    List<CutPoint> cutPoints = new List<CutPoint>();
    List<KMSelectable> children = new List<KMSelectable>();
    List<Vector3> anchorPoints = new List<Vector3>();
    List<float>[] cutWire = new List<float>[17];
    int band1 = 0; int band2 = 0;

    List<int> cuts; int curCut = -1;

    static int moduleIdCounter = 1;
    int moduleId;
    private bool moduleSolved = false;

    Transform s; Transform t; Material c;

    void Awake() {
        moduleId = moduleIdCounter++;

        s = statusRotations.PickRandom();
        t = termiRotations.PickRandom();
        c = colors.PickRandom();

        ModuleBacking.transform.rotation = s.rotation;
        Terminal.transform.rotation = t.rotation;
        //BezierPoints.transform.rotation = t.rotation;

        foreach (var p in BezierPoints.GetComponentsInChildren<Transform>()) {
            if (p.gameObject.name[0] != '.') {
                pd.Add(p.gameObject.name, p.localPosition);
                Destroy(p.gameObject);
            } }
        foreach (var p in ModuleBacking.GetComponentsInChildren<Transform>()) {
            if (p.gameObject.name[0] != '.') {
                pd.Add(p.gameObject.name, ModuleBacking.transform.localRotation * p.localPosition);
                Destroy(p.gameObject);
            } }
        foreach (var p in Terminal.GetComponentsInChildren<Transform>()) {
            if (p.gameObject.name[0] != '.') {
                pd.Add(p.gameObject.name, Terminal.transform.localRotation * p.localPosition);
                Destroy(p.gameObject);
            } }

        int statusCorner = (int)s.name.TryParseInt();
        int termiEdge = (int)t.name.TryParseInt();
        int col = (int)c.name.TryParseInt();

        cuts = new List<int> { col, col - statusCorner, col + termiEdge };

        string calcDebug = "Color: " + col + ", Status Corner: " + statusCorner + ", Terminal Edge: " + termiEdge;
        string cutDebug = "Cuts in order: " + cuts[0] + ", " + cuts[1] + ", " + cuts[2];

        Debug.LogFormat("[Just a Wire #{0}] {1}", moduleId, calcDebug);
        Debug.LogFormat("[Just a Wire #{0}] {1}", moduleId, cutDebug);

        var adjST = new List<List<int>> {
            new List<int> { 2, 3 },
            new List<int> { 4, 2 },
            new List<int> { 3, 5 },
            new List<int> { 5, 4 } };
        var oppST = new List<int> { 5, 4, 3, 2 };
        anchorPoints.AddRange(new List<Vector3> {
            pd["et" + c.name + "0"],
            pd["et" + c.name + "1"],
            pd["et" + c.name + "2"],
            pd["et" + c.name + "3"],
        });

        int termiOpp = oppST[termiEdge - 2];
        int statusOpp = oppST[statusCorner - 2];
        int i1 = Ran(0, 2);
        string np = (col == 5) ? "1" : (col > 5 && col < 9) ? "2" : "3";

        //string ugh = "";
        List<Vector3> realPoints;
        //if terminal is adjacent to status
        if (adjST[termiEdge - 2].Contains(statusCorner))
        {
            //ugh = "adj";
            if (i1 == 0)
            {
                int termiNext = adjST[statusOpp - 2]
                    [adjST[statusOpp - 2].FindIndex(x => x != termiOpp)];
                int termiLast = oppST[termiNext - 2];

                realPoints = new List<Vector3> {
                    pd["tq" + termiEdge.ToString() + np],
                    pd["tq" + termiNext.ToString() + Ran(1,6).ToString()],
                    pd["tq" + termiOpp.ToString() + Ran(1,6).ToString()],
                    pd["tq" + termiLast.ToString() + Ran(1,6).ToString()],
                    pd["s" + statusCorner.ToString()],
                };
            }
            else if (i1 == 1)
            {
                int statusLast = adjST[termiOpp - 2]
                    [adjST[termiOpp - 2].FindIndex(x => x != statusOpp)];
                int statusNext = adjST[termiEdge - 2]
                    [adjST[termiEdge - 2].FindIndex(x => x != statusCorner)];
                int termiNext = adjST[statusOpp - 2]
                    [adjST[statusOpp - 2].FindIndex(x => x != termiOpp)];

                realPoints = new List<Vector3> {
                    pd["tq" + termiEdge.ToString() + np],
                    pd["tq" + termiNext.ToString() + Ran(1,3).ToString()],
                    pd["sq" + statusOpp.ToString() + Ran(1,4).ToString()],
                    pd["sq" + statusLast.ToString() + Ran(1,4).ToString()],
                    pd["s" + statusCorner.ToString()],
                };
            }
            else
            {
                int statusNext = adjST[termiEdge - 2]
                    [adjST[termiEdge - 2].FindIndex(x => x != statusCorner)];
                int termiLast = adjST[statusCorner - 2]
                    [adjST[statusCorner - 2].FindIndex(x => x != termiEdge)];
                int statusLast = adjST[termiOpp - 2]
                    [adjST[termiOpp - 2].FindIndex(x => x != statusOpp)];
                int termiNext = adjST[statusOpp - 2]
                    [adjST[statusOpp - 2].FindIndex(x => x != termiOpp)];

                realPoints = new List<Vector3> {
                    pd["tq" + termiEdge.ToString() + np],
                    pd["tq" + termiNext.ToString() + Ran(1,3).ToString()],
                    pd["tq" + termiOpp.ToString() + Ran(7,9).ToString()],
                    pd["tq" + termiLast.ToString() + Ran(1,3).ToString()],
                    pd["s" + statusCorner.ToString()],
                };
            }
        }
        //if terminal is NOT adjacent to status
        else
        {
            //ugh = "not";
            if (i1 == 0)
            {
                int statusLast = adjST[termiOpp - 2]
                    [adjST[termiOpp - 2].FindIndex(x => x != statusCorner)];
                int termiLast = adjST[statusCorner - 2]
                    [adjST[statusCorner - 2].FindIndex(x => x != termiOpp)];
                int termiNext = adjST[statusOpp - 2]
                    [adjST[statusOpp - 2].FindIndex(x => x != termiEdge)];

                realPoints = new List<Vector3> {
                    pd["tq" + termiEdge.ToString() + np],
                    pd["tq" + termiLast.ToString() + Ran(1,6).ToString()],
                    pd["tq" + termiNext.ToString() + Ran(1,6).ToString()],
                    pd["sq" + statusLast.ToString() + Ran(1,4).ToString()],
                    pd["s" + statusCorner.ToString()],
                };
            }
            else if (i1 == 1)
            {
                int statusLast = adjST[termiOpp - 2]
                    [adjST[termiOpp - 2].FindIndex(x => x != statusCorner)];
                int termiLast = adjST[statusCorner - 2]
                    [adjST[statusCorner - 2].FindIndex(x => x != termiOpp)];
                int termiNext = adjST[statusOpp - 2]
                    [adjST[statusOpp - 2].FindIndex(x => x != termiEdge)];

                realPoints = new List<Vector3> {
                    pd["tq" + termiEdge.ToString() + np],
                    pd["sq" + statusOpp.ToString() + Ran(1,4).ToString()],
                    pd["tq" + termiNext.ToString() + Ran(1,3).ToString()],
                    pd["c" + Ran(1,9).ToString()],
                    pd["tq" + termiLast.ToString() + Ran(1,3).ToString()],
                    pd["s" + statusCorner.ToString()],
                };
            }
            else
            {
                int termiNext = adjST[statusOpp - 2]
                    [adjST[statusOpp - 2].FindIndex(x => x != termiEdge)];

                realPoints = new List<Vector3> {
                    pd["tq" + termiEdge.ToString() + np],
                    pd["tq" + termiNext.ToString() + Ran(1,6).ToString()],
                    pd["tq" + termiOpp.ToString() + Ran(1,6).ToString()],
                    pd["s" + statusCorner.ToString()],
                };

            }
        }

        //Debug.Log(moduleId.ToString() + ": " + i1.ToString() + ", " + ugh);

        anchorPoints.AddRange(realPoints);
        anchorPoints.AddRange(new List<Vector3> { pd["es0"], pd["es1"], pd["es2"], });
        curvePoints = GenerateBezierCurve(anchorPoints, curveSegments); //new List<Vector3>();

        //Debug.Log(curvePoints.Count * wireSides);

        cutWire[0] = new List<float> { 0, 0 };
        cutWire[16] = new List<float> { curvePoints.Count - 1, curvePoints.Count - 1 };

        // find length between 29 points
        float totalDistance = 0f;
        for (int i = band1; i < band2; i++) { totalDistance += Vector3.Distance(curvePoints[i], curvePoints[i + 1]); }
        float section29 = totalDistance /= 29f;

        // find 29 points (15 cuts, 14 wiretaps)
        float tempDistance = 0f;
        for (int i = band1; i < curvePoints.Count; i++)
        {
            tempDistance += Vector3.Distance(curvePoints[i], curvePoints[i + 1]);
            if (tempDistance > totalDistance)
            {
                twennypo.Add(i); tempDistance = 0f;
            }
            if (twennypo.Count == 30) { break; }
        }
        tempDistance = 0f;

        band2 = twennypo[29]; twennypo.RemoveAt(29);

        // find index to wiretaps
        int idc1 = twennypo[28 - (Ran(cuts[1], cuts[0] - 1) * 2 + 1)];
        int idc2 = twennypo[28 - (Ran(cuts[0], cuts[2] - 1) * 2 + 1)];

        // spawn and rotate wiretaps
        var iq1 = Quaternion.LookRotation((curvePoints[idc1 + 1] - curvePoints[idc1]).normalized);
        var iq2 = Quaternion.LookRotation((curvePoints[idc2 + 1] - curvePoints[idc2]).normalized);

        var io1 = Instantiate(IDC, Wire.transform); io1.transform.localPosition = curvePoints[idc1]; io1.transform.localRotation = iq1;
        foreach (var mes in io1.GetComponentsInChildren<MeshRenderer>()) { mes.enabled = true; }
        var io2 = Instantiate(IDC, Wire.transform); io2.transform.localPosition = curvePoints[idc2]; io2.transform.localRotation = iq2;
        foreach (var mes in io2.GetComponentsInChildren<MeshRenderer>()) { mes.enabled = true; }

        // find start/end of slope through wiretaps
        var il1 = TrueLength(idc1, slopeLength); //Debug.Log(ii1[0].ToString() + " + " + ii1[1].ToString());
        var il2 = TrueLength(idc2, slopeLength);

        // generate slopes
        for (int i = (int)il1[0]; i < il1[1] + 1; i++)
        {
            var lala = curvePoints[i]; float inc = (i - il1[0]) / (il1[1] - il1[0]);
            lala.y += (Mathf.Cos((2f * Mathf.PI * inc) - Mathf.PI) + 1f) * slopeHeight;
            if (lala.y > 0.027025f) { lala.y = 0.027025f; }
            curvePoints[i] = lala;
        }
        for (int i = (int)il2[0]; i < il2[1] + 1; i++)
        {
            var lala = curvePoints[i]; float inc = (i - il2[0]) / (il2[1] - il2[0]);
            lala.y += (Mathf.Cos((2f * Mathf.PI * inc) - Mathf.PI) + 1f) * slopeHeight;
            if (lala.y > 0.027025f) { lala.y = 0.027025f; }
            curvePoints[i] = lala;
        }

        // assign cut points & generate highlights
        for (int i = 0; i < twennypo.Count; i += 2)
        {
            var ix = TrueLength(twennypo[i], section29 / 1.5f);
            var obj = Instantiate(Point, Wire.transform);

            obj.transform.localPosition = curvePoints[twennypo[i]]; obj.transform.localScale *= .9f;
            obj.name = (14 - (i / 2)).ToString();

            var high = obj.transform.GetChild(0).gameObject;
            GenerateWireMeshNEW((int)ix[0], (int)ix[1], high, wireRadius * 2f, false, true, c);
            var position = curvePoints[twennypo[i]] * -1; position.y = 0.0025f;
            high.transform.localPosition = position; high.transform.localScale *= .89f;

            //obj.GetComponent<KMSelectable>().Highlight = high.GetComponent<KMHighlightable>();
            cutPoints.Add(new CutPoint(obj, obj.GetComponent<KMSelectable>(), twennypo[i], 14 - (i / 2)));
        }

        // assign selectables
        foreach (CutPoint pnt in cutPoints)
        {
            children.Add(pnt.sel);
            pnt.sel.OnInteract += delegate () {
                curCut++;
                StartCoroutine(WireTimer(pnt.cut));
                HandleCut(pnt.mid, pnt.cut);
                Audio.PlaySoundAtTransform(Clips[Ran(0, 2)].name, theModule.transform);
                Destroy(pnt.obj);
                return false;
            }; moduleSelect.Children = children.ToArray();
        }
        moduleSelect.UpdateChildrenProperly();

        // generate bands
        var b1 = TrueLength(band1, bandLength);
        var b2 = TrueLength(band2, bandLength);
        GenerateWireMeshNEW((int)b1[0], (int)b1[1], Band1, wireRadius * 1.25f, false, false, grayWireMat);
        GenerateWireMeshNEW((int)b2[0], (int)b2[1], Band2, wireRadius * 1.25f, false, false, grayWireMat);

        // generate inner wire
        var cts = new List<List<float>>();
        cts.Add(new List<float> { 0, 0 });
        for (int i = 0; i < twennypo.Count; i += 2)
        {
            cts.Add(TrueLength(twennypo[i], cutLength / 2f));
        }
        cts.Add(new List<float> { curvePoints.Count - 1, curvePoints.Count - 1 });

        for (int i = 0; i < cts.Count - 1; i++)
        {
            GenerateWireMeshNEW(
                (int)cts[i][1],
                (int)cts[i + 1][0] - 1,
                innerWire, wireRadius / 2.25f, true, false, grayWireMat);
            //Debug.Log(((int)cutWireList[i][1]).ToString() + "-" + ((int)cutWireList[i + 1][0]).ToString() + " vert=" + vertices.Count + " inc" + ((i * 2) + 1).ToString());
        }

        mesh.Clear();
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals();

        vertices.Clear();
        triangles.Clear();

        // generate real wire
        GenerateWireMeshNEW(0, curvePoints.Count() - 2, Wire, wireRadius, false, false, c);

        //for (int i = 0; i < twennypo.Count; i++) { if (i % 2 == 0) { var u = Spawn(SPHERE, curvePoints[twennypo[i]], .0075f); u.GetComponent<MeshRenderer>().material = c; } }

        //                             %                   %
        //                       3           6                    11
        //                           4       6       8      
        // et2 et3 t 0 . 1 . 2 . 3 . 4 . 5 . 6 . 7 . 8 . 9 . 10 . 11 . 12 . 13 . 14 s es1 es2
        //         0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5 6 7 8 9 0 1  2 3  4 5  6 7  8 9  0 1   2
        //         0                   1                   2                        3
        //           0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5 6 7 8 9 0  1 2  3 4  5 6  7 8    
        //   


    }

    // Use this for initialization
    void Start()
    {
        seconds = JsonConvert.DeserializeObject<ModSettingsJSON>(modSettings.Settings).Seconds;
    }

    List<Vector3> GenerateBezierCurve(List<Vector3> anchors, float segments)
    {
        List<Vector3> Points = new List<Vector3>();

        for (int i = 0; i < anchors.Count; i++)
        {
            if (i > 0 && i != anchors.Count - 1) {
                var direction = (anchors[i - 1] - anchors[i + 1]).normalized;
                var distance1 = Vector3.Distance(anchors[i - 1], anchors[i]) / 2f;
                var distance2 = Vector3.Distance(anchors[i], anchors[i + 1]) / 2f;
                //var real = (distance1 < distance2) ? distance1 : distance2;

                Points.Add(anchors[i] + direction * distance1);
                Points.Add(anchors[i]);
                Points.Add(anchors[i] + direction * -distance2);
            }
            else if (i == 0) {
                Points.Add(anchors[i]);
                Points.Add(Vector3.Lerp(anchors[i], anchors[i + 1], .25f));
            }
            else {
                Points.Add(Vector3.Lerp(anchors[i], anchors[i - 1], .25f));
                Points.Add(anchors[i]);
            }
        }


        List<Vector3> allPoints = new List<Vector3>();
        for (int i = 0; i < Points.Count - 3; i += 3) {
            for (int n = 0; n < curveSegments; n++) {
                allPoints.Add(CubicCurve(Points[i], Points[i + 1], Points[i + 2], Points[i + 3], n / segments));
            }
        }

        List<Vector3> somePoints = new List<Vector3>();
        somePoints.Add(allPoints[0]);
        float curDis = 0f;

        for (int i = 1; i < allPoints.Count; i++) {
            curDis += Vector3.Distance(allPoints[i - 1], allPoints[i]);
            if (curDis >= pointDensity) {
                curDis = 0f;
                somePoints.Add(allPoints[i]); }
            if (i > curveSegments * 4 && band1 == 0) { band1 = somePoints.Count - (bandDistance*2); }
            else if (i > curveSegments * (anchorPoints.Count - 4) && band2 == 0) { band2 = somePoints.Count - (int)(bandDistance/1.75); }
        }

        return somePoints;
    }
    Vector3 QuadraticCurve(Vector3 a, Vector3 b, Vector3 c, float t)
    {
        Vector3 p0 = Vector3.Lerp(a, b, t);
        Vector3 p1 = Vector3.Lerp(b, c, t);
        return Vector3.Lerp(p0, p1, t);
    }
    Vector3 CubicCurve(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t)
    {
        Vector3 p0 = QuadraticCurve(a, b, c, t);
        Vector3 p1 = QuadraticCurve(b, c, d, t);
        return Vector3.Lerp(p0, p1, t);
    }

    float time = 0f; float seconds = 1f;
    IEnumerator WireTimer(int point)
    {
        Debug.LogFormat("[Just a Wire #{0}] Cut {1}: {2}th point", moduleId, curCut + 1, point);
        if (moduleSolved) {
            if (curCut == 14) {
                Debug.LogFormat("[Just a Wire #{0}] ur a fruity lil ninja arentya", moduleId); }
            yield break;
        }
        else if (cuts[curCut] != point) {
            moduleSolved = true; GetComponent<KMBombModule>().HandleStrike();
            Debug.LogFormat("[Just a Wire #{0}] aww... wrong cut... you were supposed cut the {1}th point dummy ^u^", moduleId, cuts[curCut]);
            yield return new WaitForSeconds(1f);
            GetComponent<KMBombModule>().HandlePass();
        }
        else if (curCut == 0) {
            while (!moduleSolved && time < seconds) { time += .01f; yield return new WaitForSeconds(.01f); }
            if (!moduleSolved) {
                moduleSolved = true; GetComponent<KMBombModule>().HandleStrike();
                Debug.LogFormat("[Just a Wire #{0}] awwww... you ran out of time... but it's ok! youll do better next time :3", moduleId);
                yield return new WaitForSeconds(1f);
                GetComponent<KMBombModule>().HandlePass();
            }
        }
        else if (curCut > 1) {
            moduleSolved = true; 
            Debug.LogFormat("[Just a Wire #{0}] YAY YOU DID IT YAY YIPPEE YAY YIPPE YAY!!!!!", moduleId);
            Debug.LogFormat("[Just a Wire #{0}] if you were late by just {1} seconds you would have FAILED! glad you didnt tho haha...", moduleId, Math.Round(1f - time, 2));
            GetComponent<KMBombModule>().HandlePass();
        }
    }
    
    GameObject Spawn(GameObject obj, Vector3 pos, float scale)
    {
        var thing = Instantiate(obj, pos, 
            Quaternion.Euler(pos.x, pos.y, pos.z),
            theModule.transform);
        thing.transform.localScale *= scale;
        return thing;
    }

    public float curveSegments; // Smoothness between points
    public float wireRadius; // how wide wire
    public int wireSides; // how round wire
    public float pointDensity; // how dense points
    public int bandDistance; // Distance the start/end bands are from endpoints
    public float bandLength; // how long band
    public float slopeLength; // how long slope
    public float slopeHeight; // how tall slope
    public float cutLength; // how thick cut

    List<List<float>> cutWireList = new List<List<float>>();
    List<int> pointInds;
    List<Vector3> curvePoints;
    List<Vector3> vertices = new List<Vector3>();
    List<int> triangles = new List<int>();
    Mesh mesh;
    public class CutPoint
    {
        public GameObject obj;
        public KMSelectable sel;
        //public GameObject high;

        public int mid;
        public int cut;

        public CutPoint(GameObject o, KMSelectable s, int mi, int c)
        {
            obj = o;
            sel = s;
            mid = mi;
            cut = c;
            //high = sel.GetComponent<KMSelectable>();
        }
    }

    void HandleCut(int mid, int cut)
    {
        var cx = TrueLength(mid, cutLength);
        cutWire[14 - cut + 1] = cx;
        cutWireList.Clear();

        for (int i = 0; i < 17; i++) {
            if (cutWire[i] != null) {
                cutWireList.Add(cutWire[i]);
            }
        }
        for (int i = 0; i < cutWireList.Count - 1; i++) {
            GenerateWireMeshNEW(
                (int)cutWireList[i][1],
                (int)cutWireList[i + 1][0] - 1,
                Wire, wireRadius, true, false, c);
            //Debug.Log(((int)cutWireList[i][1]).ToString() + "-" + ((int)cutWireList[i + 1][0]).ToString() + " vert=" + vertices.Count + " inc" + ((i * 2) + 1).ToString());
        }

        mesh.Clear();
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals();

        vertices.Clear();
        triangles.Clear();

    }

    void GenerateWireMeshNEW(int start, int end, GameObject obj, float rad, bool regen, bool high, Material mat)
    {
        mesh = new Mesh();
        obj.GetComponent<MeshFilter>().mesh = mesh;
        if (!high) { obj.GetComponent<MeshRenderer>().material = mat; }
        else {
            var clone = obj.transform.Find("Highlight(Clone)");
            if (clone != null)
                clone.GetComponent<MeshFilter>().mesh = mesh;
        }

        for (int i = 0; i < curvePoints.Count; i++) { GenerateCircleVertices(i, rad); }
        GenerateTriangles(start, end);

        if (!regen) {
            mesh.Clear();
            mesh.vertices = vertices.ToArray();
            mesh.triangles = triangles.ToArray();
            mesh.RecalculateNormals();

            triangles.Clear();
            vertices.Clear();
        }
    }
    void GenerateTriangles(int start, int end)
    {
        start *= wireSides + 1; 
        end *= wireSides + 1;
        
        //Debug.Log(start + " " + (start + wireSides + 1)); 
        for (int i = start; i < start + wireSides; i++) {
            //      0               0 + 4 = 4
            //                   0 + 4 - 1 = 3
            int c = 0; if (i == start + wireSides - 1) { c = wireSides;
                //Spawn(SPHERE, vertices[i + 1], .01f);
            }
            triangles.AddRange(new List<int> {
                //              0   1   2   3  
                start,    //    0   0   0   0  
                i + 1,    //    1   2   3   4
                i + 2 - c //    2   3   4   1
            });
        }
        

        // 012 023 034 045 056 061
        // 012 023 034 045 056 067 078 081

        for (int circInd = start + 1; circInd + wireSides < end; circInd += wireSides + 1) {
            //Debug.Log(circInd.ToString() + "    " + inc.ToString());
            for (int v = 0; v < wireSides; v++)
            {
                int c = 0; if (v == wireSides - 1) { c = wireSides; }
                int cv = circInd + v;
                //      1, 10, 2         8, 16, 1
                //      2, 10, 11        1, 16, 9
                triangles.AddRange(new List<int> {
                    cv,
                    cv + wireSides + 1,
                    cv + 1 - c
                });
                triangles.AddRange(new List<int> {
                    cv + 1 - c,
                    cv + wireSides + 1,
                    cv + wireSides + 2 - c
                });

                //Debug.Log("(" + cv + " " + (cv + wireSides) + " " + (cv + 1 - c) + ") (" + (cv + 1 - c) + " " + (cv + wireSides) + " " + (cv + wireSides + 1 - c) + ")");
            }
        }

        
        //Debug.Log(end + " " + (end + wireSides + 1));
        for (int i = end - wireSides - 1; i < end; i++) {
            // 15 - 4 - 1 = 10       15
            //                  15 + 4 - 1 = 18
            int c = 0; if (i == end - 2) { c = wireSides;
                //Spawn(SPHERE, vertices[i + 1], .01f);
            }
            triangles.AddRange(new List<int> {
                                        //  10  11  12  13
                end - wireSides - 1,    //  10  10  10  10
                i + 2 - c,              //  12  13  14  11
                i + 1,                  //  11  12  13  14
            });
        }
        

        /*
         * 
         *  0- 1 2 3 4     5- 6 7 8 9   10- 11 12 13 14    15- 16 17 18 19
         * 
         *  0   1 2 3 4 5 6 7 8    9    10 11 12 13 14 15 16 17     18    19 20 21 22 23 24 25 26    27     28 29 30 31 32 33 34 35
         *  0   1 2 3 4 5 6 7 8    9    10    11 12 13 14 15 16 17 18    19    20    21 22 23 24 25 26 27 28   29    30   31 32 33 34 35 36 37 38   39
         *      1 9 2 10    8, 16, 1   16, 1, 9
         *                  8, 16, 9   16, 9, 17
         * 
         * 
        */


    }
    void GenerateCircleVertices(int i, float rad)
    {
        vertices.Add(curvePoints[i]);
        Vector3 current;
        Vector3 target;
        if (i == 0) {
            current = curvePoints[i];
            target = curvePoints[i + 1];
        }
        else if (i == curvePoints.Count - 1) {
            current = curvePoints[i - 1];
            target = curvePoints[i];
        }
        else {
            current = curvePoints[i - 1];
            target = curvePoints[i + 1];
        }

        var forwardRot = Quaternion.LookRotation((target-current).normalized);
        for (int n = 0; n < wireSides; n++)
        {
            float x = rad * Mathf.Sin(2 * Mathf.PI * n / wireSides);
            float y = rad * Mathf.Cos(2 * Mathf.PI * n / wireSides);
            
            Vector3 vtcOffset = new Vector3(x, y, 0);
            Vector3 vtcRotated = forwardRot * vtcOffset;
            Vector3 newVtc = target - vtcRotated;

            vertices.Add(newVtc);
        }
        
    }

    List<float> TrueLength(int middle, float length)
    {
        float l = 0f; int iS = middle; int iE = middle; int clear = 0;

        while (l < length) {
            l += Vector3.Distance(curvePoints[iE], curvePoints[iE + 1]); iE++;
            clear++; if (clear == 100) { break; }
        }
        l = 0f; clear = 0;
        while (l < length) {
            l += Vector3.Distance(curvePoints[iS], curvePoints[iS - 1]); iS--;
            clear++; if (clear == 100) { break; }
        }

        return new List<float> { iS, iE };
    }
    int Ran(int a, int b) { return Random.Range(a, b + 1); }

    static readonly TweaksEditorSettings TweaksEditorSettings = TweaksEditorSettings
        .CreateListing("Just a Wire", "frogJustWire")
        .Register<ModuleModSetting>()
        .BuildAndClear();

}

[Serializable]
struct ModuleModSetting
{
    [TweaksSetting.Number("Seconds until a strike is incurred (after the first cut). Default is 1 second.")]
    public float Seconds { get; set; }
}